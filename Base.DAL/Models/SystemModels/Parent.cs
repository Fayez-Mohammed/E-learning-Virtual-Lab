using Base.DAL.Models.BaseModels;
namespace Base.DAL.Models.SystemModels
{
    public class Parent : BaseEntity
{
    public string UserId { get; set; }
    public string StudentId { get; set; }


        public virtual ApplicationUser? User { get; set; }

        public virtual Student Student { get; set; }
}}