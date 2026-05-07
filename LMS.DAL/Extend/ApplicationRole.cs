using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LMS.DAL.Extend
{
    public class ApplicationRole:IdentityRole
    {
        public ApplicationRole()
        {
            IsActive = true;
        }
        public bool IsActive { get; set; }
        [Required(ErrorMessage ="Role Name is required")]
        public override string Name { get => base.Name; set => base.Name = value; }
    }
}
