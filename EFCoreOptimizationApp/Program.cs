using EFCoreOptimizationApp;
using System;
using System.Linq;

using var context = new AppDbContext();

try
{
    var count = context.Orders.Count();
    Console.WriteLine($"\n[SUCCESS] Связь с докером есть! Заказов в базе: {count}\n");
}
catch (Exception ex)
{
    Console.WriteLine($"\n[ERROR] Что-то пошло по пизде: {ex.Message}\n");
}