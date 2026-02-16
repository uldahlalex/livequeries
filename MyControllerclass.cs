using livequeriesdemo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StateleSSE.AspNetCore;
using StateleSSE.AspNetCore.EfRealtime;

public class MyControllerclass(AppDb db, 
    IRealtimeManager realtimeManager,
    ISseBackplane backplane) : RealtimeControllerBase(backplane)
{
    [HttpGet(nameof(MyEndpoint))]
    public async Task MyEndpoint(string connectionId)
    {
        await backplane.Groups.AddToGroupAsync(connectionId, "room1");
        realtimeManager.Subscribe<AppDb>(connectionId, "room1",
            snapshot =>
            {
                return snapshot.HasChanges<MyEntity>();
            },
            async context =>
            {
                return context.Entities.ToList();
            }
            );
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
}