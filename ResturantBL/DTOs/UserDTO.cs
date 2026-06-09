using ResturantDAL.Entities;
using ResturantDAL.Entities.enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ResturantBL.DTOs
{
    public record UserDTO(string Id, string Name, string Username, string Password, Role Role, string Email);
}
