using SqlSugar;

namespace CurveCollect.APP.Views.Curves.Model
{
    
    [SugarTable]
    public class CurveRecord
    {
        [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
        public int ID
        {
            get; set;
        }
        public DateTime Time
        {
            get; set;
        }
        
        public string? ProductName { get; set; } = string.Empty;

        public string? Barcode { get; set; } = string.Empty;

        public bool Result { get; set; } = false;
        
        public float MaxPress_P1 { get; set; }

        public float MaxDis_P1 { get; set; } 

        public bool Result_P1 { get; set; }

        public float MaxPress_P2 { get; set; }

        public float MaxDis_P2 { get; set; } 

        public bool Result_P2 { get; set; } 


        public float MaxPress_P3 { get; set; } 

        public float MaxDis_P3 { get; set; } 

        public bool Result_P3 { get; set; } 



        public float MaxPress_P4 { get; set; } 

        public float MaxDis_P4 { get; set; } 

        public bool Result_P4 { get; set; } 
        
        
        public float MaxPress_P5 { get; set; } 

        public float MaxDis_P5 { get; set; } 

        public bool Result_P5 { get; set; } 
        
        
        
        public float MaxPress_P6 { get; set; } 

        public float MaxDis_P6 { get; set; } 

        public bool Result_P6 { get; set; } 
        
        
        public string? Message { get; set; } 

    }
}
