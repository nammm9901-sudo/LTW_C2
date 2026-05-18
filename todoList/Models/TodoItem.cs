using System.ComponentModel.DataAnnotations;

namespace todoList.Models
{
    public class todoItem
    {
        [Display(Name = "Mã công việc")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên công việc không được để trống")]
        [Display(Name = "Tên công việc")]
        public string Title { get; set; }

        [Display(Name = "Trạng thái hoàn thành")]
        public bool IsCompleted { get; set; }
    }
}
