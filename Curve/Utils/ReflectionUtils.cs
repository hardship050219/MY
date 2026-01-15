using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace DIPTest.Utils;

public static class ReflectionUtils
{
    public static Func<IEnumerable<PropertyInfo>, IEnumerable<PropertyInfo>> NoInjectPropAttrFilter { get; } =
        t => t.Where(item => false == item.IsDefined(typeof(NoInjectAttribute)));

    /// <summary>
    /// 属性注入
    /// </summary>
    /// <param name="dest">注入目标</param>
    /// <param name="source">注入的源信息</param>
    /// <param name="filter">注入目标的属性过滤器</param>
    public static void InjectPropertiesFromDict(
        object dest,
        IReadOnlyDictionary<string, object> source,
        Func<IEnumerable<PropertyInfo>, IEnumerable<PropertyInfo>>? filter = null)
    {
        var type = dest.GetType();
        var propertyInfos = type.GetProperties();
        var selectedPropertyInfos = filter == null ? propertyInfos : filter.Invoke(propertyInfos);
        foreach (var propertyInfo in selectedPropertyInfos)
        {
            if (false == source.TryGetValue(propertyInfo.Name, out var injectValue))
            {
                continue;
            }

            propertyInfo.SetValue(dest, injectValue, null);
        }
    }
    
    /// <summary>
    /// 属性注入，使用 NoInjectAttribute进行过滤
    /// </summary>
    /// <param name="dest">注入目标</param>
    /// <param name="source">注入的源信息</param>
    public static void InjectPropertiesFromDictUseNoInjectPropAttrFilter(
        object dest,
        IReadOnlyDictionary<string, object> source) => InjectPropertiesFromDict(dest, source, NoInjectPropAttrFilter);

    /// <summary>
    /// 属性注入
    /// </summary>
    /// <param name="dest">注入目标</param>
    /// <param name="source">注入的源信息</param>
    /// <param name="filter">注入目标的属性过滤器</param>
    public static void InjectPropertiesFromObject(
        object dest,
        object source,
        Func<IEnumerable<PropertyInfo>, IEnumerable<PropertyInfo>>? filter = null)
    {
        var destPropertyInfos = dest.GetType().GetProperties();
        var destSelectedPropertyInfos = filter == null ? destPropertyInfos : filter.Invoke(destPropertyInfos);
        var srcPropertyInfos = source.GetType().GetProperties();

        foreach (var destPropItemInfo in destSelectedPropertyInfos)
        {
            var srcPropItemInfo = srcPropertyInfos.FirstOrDefault(t => t.Name == destPropItemInfo.Name);
            if (srcPropItemInfo == null)
            {
                continue;
            }

            var injectValue = srcPropItemInfo.GetValue(source, null);
            destPropItemInfo.SetValue(dest, injectValue, null);
        }
    }
    /// <summary>
    /// 属性注入，使用 NoInjectAttribute进行过滤
    /// </summary>
    /// <param name="dest">注入目标</param>
    /// <param name="source">注入的源信息</param>
    public static void InjectPropertiesFromObjectUseNoInjectPropAttrFilter(
        object dest,
        object source) => InjectPropertiesFromObject(dest, source, NoInjectPropAttrFilter);
}

[AttributeUsage(AttributeTargets.Property)]
public class NoInjectAttribute : Attribute
{
}