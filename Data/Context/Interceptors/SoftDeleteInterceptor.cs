using Data.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniShop.Context.Interceptors
{
    public class SoftDeleteInterceptor : SaveChangesInterceptor
    {
        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            if (eventData is null) return result;
            
            foreach(var entry in eventData.Context.ChangeTracker.Entries())
            {
                if (entry is null || entry.State != EntityState.Deleted || !(entry.Entity is ISoftDeletable entity))
                    continue;

                Console.WriteLine($"[INTERCEPTOR] Modefying Instead of Deleting");
                entry.State = EntityState.Modified;
                entity.IsDeleted = true;
            }

            return result;
        }
    }
}
