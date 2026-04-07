using System;
using Laborationn.Models;
using System.Collections.Generic;
namespace Laborationn.DTO;
public partial class UserDTO{
    public User user { get; set; }
    public string token { get; set; }
}