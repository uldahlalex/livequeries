using livequeriesdemo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StateleSSE.AspNetCore;
using StateleSSE.AspNetCore.EfRealtime;

public class MyControllerclass(AppDb db, 
    IRealtimeManager realtimeManager,
    ISseBackplane backplane) : RealtimeControllerBase(backplane)
{
    [HttpGet(nameof(MyEndpoint))]
    public async Task<RealtimeListenResponse<List<MyEntity>>> MyEndpoint(string connectionId)
    {
        var group = "room1";
        await backplane.Groups.AddToGroupAsync(connectionId, group);
        realtimeManager.Subscribe<AppDb>(connectionId, group,
            snapshot =>
            {
                return snapshot.HasAdded<MyEntity>();
            },
            async context =>
            {
                return await context.Entities.ToListAsync();
            }
            );
        return new RealtimeListenResponse<List<MyEntity>>(group, db.Entities.ToList());
    }
    
    [HttpPost(nameof(Insert))]
    public async Task Insert()
    {
        //data validation
        db.Entities.Add(new MyEntity()
        {
            Id = new Random().Next(),
            MyProperty = "hello world"
        });
        db.SaveChanges();
    }

    [HttpPut(nameof(Update))]
    public async Task Update([FromBody]MyEntity dto)
    {
        //validatoin
        var entity = db.Entities.FirstOrDefault(d => d.Id == dto.Id);
        // custom logic
        db.Entry(entity).CurrentValues.SetValues(dto);
        db.SaveChanges();
    }

    [HttpDelete(nameof(Delete))]
    public async Task Delete([FromBody]MyEntity dto)
    {
        var entity = db.Entities.FirstOrDefault(d => d.Id == dto.Id);
        db.Entities.Remove(entity);
        db.SaveChanges();
    }
    
}