using E_Commerce.Models;

using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

public class OrderVM
{
    public OrderHeader OrderHeader { get; set; } = new();

    [ValidateNever]
    public IEnumerable<OrderDetail> OrderDetailList { get; set; } = new List<OrderDetail>();
}