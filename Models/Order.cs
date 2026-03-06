using System;
using System.Collections.Generic;

namespace api.Models;

public partial class Order
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public decimal TotalPrice { get; set; }


}
