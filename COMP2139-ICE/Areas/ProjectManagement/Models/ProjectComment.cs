using System.ComponentModel.DataAnnotations;

namespace COMP2139_ICE.Areas.ProjectManagement.Models;


public class ProjectComment
{
    [Key]
    public int CommentId { get; set; }
    [Required]
    public string Content { get; set; } = string.Empty;
    public int ProjectId { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public Project? Project { get; set; }
}