using System;
using System.Collections.Generic;
using System.Text;

namespace ControleDespesas.Infra
{
    public static class DbInitializer
    {
        public static void EnsureCreated()
        {
            using var db = new AppDbContext();
            db.Database.EnsureCreated();
        }
    }
}
