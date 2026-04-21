using SQLite;

namespace HuiJiaLe.Mini.Models;

// 老人档案
public class ElderProfile
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    
    public string Name { get; set; } = "";
    
    public string Address { get; set; } = "";
    
    public string BloodType { get; set; } = "";
    
    public string MedicalInfo { get; set; } = "";
    
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}

// 紧急联系人
public class EmergencyContact
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    
    public string Name { get; set; } = "";
    
    public string Phone { get; set; } = "";
    
    public string Relation { get; set; } = "女儿";
    
    public int SortOrder { get; set; } = 0;
}
