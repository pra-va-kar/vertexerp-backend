using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace VertexERP.Domain.Entities
{
    public class ApplicationRoleClaim : IdentityRoleClaim<string>
    {
        [ForeignKey(nameof(AppModule))]
        public int ModuleId { get; set; }
        public virtual AppModule AppModule { get; set; }
    }
}
