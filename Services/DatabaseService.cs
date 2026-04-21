using SQLite;
using HuiJiaLe.Mini.Models;

namespace HuiJiaLe.Mini.Services;

public class DatabaseService
{
    private SQLiteAsyncConnection? _database;
    private readonly string _databasePath;

    public DatabaseService()
    {
        _databasePath = Path.Combine(FileSystem.AppDataDirectory, "huijiale.db3");
    }

    private async Task<SQLiteAsyncConnection> GetConnectionAsync()
    {
        if (_database is not null)
            return _database;

        _database = new SQLiteAsyncConnection(_databasePath);
        
        // 创建表
        await _database.CreateTableAsync<ElderProfile>();
        await _database.CreateTableAsync<EmergencyContact>();
        
        // 如果没有数据，插入默认数据
        var profileCount = await _database.Table<ElderProfile>().CountAsync();
        if (profileCount == 0)
        {
            await InitDefaultDataAsync();
        }

        return _database;
    }

    private async Task InitDefaultDataAsync()
    {
        // 默认老人档案
        var profile = new ElderProfile
        {
            Name = "张爷爷",
            Address = "北京市朝阳区XX小区1号楼2单元301",
            BloodType = "A型",
            MedicalInfo = "高血压、糖尿病"
        };
        await _database!.InsertAsync(profile);

        // 默认联系人
        var contacts = new List<EmergencyContact>
        {
            new() { Name = "张小花", Phone = "13800138001", Relation = "女儿", SortOrder = 1 },
            new() { Name = "张小明", Phone = "13900139002", Relation = "儿子", SortOrder = 2 },
            new() { Name = "李阿姨", Phone = "13700137003", Relation = "邻居", SortOrder = 3 }
        };
        await _database.InsertAllAsync(contacts);
    }

    // 获取老人档案
    public async Task<ElderProfile> GetProfileAsync()
    {
        var db = await GetConnectionAsync();
        var profile = await db.Table<ElderProfile>().FirstOrDefaultAsync();
        return profile ?? new ElderProfile { Name = "未设置", Address = "未设置" };
    }

    // 保存老人档案
    public async Task SaveProfileAsync(ElderProfile profile)
    {
        var db = await GetConnectionAsync();
        profile.UpdatedAt = DateTime.Now;
        
        if (profile.Id == 0)
            await db.InsertAsync(profile);
        else
            await db.UpdateAsync(profile);
    }

    // 获取所有联系人
    public async Task<List<EmergencyContact>> GetContactsAsync()
    {
        var db = await GetConnectionAsync();
        return await db.Table<EmergencyContact>()
            .OrderBy(c => c.SortOrder)
            .ToListAsync();
    }

    // 保存联系人列表
    public async Task SaveContactsAsync(List<EmergencyContact> contacts)
    {
        var db = await GetConnectionAsync();
        
        // 更新排序
        for (int i = 0; i < contacts.Count; i++)
        {
            contacts[i].SortOrder = i + 1;
        }
        
        // 删除旧数据，插入新数据
        await db.DeleteAllAsync<EmergencyContact>();
        await db.InsertAllAsync(contacts);
    }

    // 添加联系人
    public async Task AddContactAsync(EmergencyContact contact)
    {
        var db = await GetConnectionAsync();
        var maxOrder = await db.Table<EmergencyContact>()
            .OrderByDescending(c => c.SortOrder)
            .FirstOrDefaultAsync();
        contact.SortOrder = (maxOrder?.SortOrder ?? 0) + 1;
        await db.InsertAsync(contact);
    }

    // 删除联系人
    public async Task DeleteContactAsync(int id)
    {
        var db = await GetConnectionAsync();
        await db.DeleteAsync<EmergencyContact>(id);
    }
}
