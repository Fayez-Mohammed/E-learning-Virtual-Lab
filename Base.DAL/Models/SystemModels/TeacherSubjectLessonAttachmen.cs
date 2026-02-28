using Base.DAL.Models.BaseModels;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
namespace Base.DAL.Models.SystemModels

{
    public class TeacherSubjectLessonAttachment : BaseEntity
{
    public string TeacherSubjectLessonId { get; set; }
    public string Attachment { get; set; }
        [DataType(DataType.Url)]
        public  string AttachmentURL { get; set; }
        public string AttachmentTitle { get; set; }
    public string AttachmentDescription { get; set; }


        public virtual TeacherSubjectLesson Lesson { get; set; }
}}