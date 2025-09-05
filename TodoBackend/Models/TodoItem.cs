// Models/TodoItem.cs
using System;
using System.ComponentModel.DataAnnotations;

namespace TodoBackend.Models
{
    public class TodoItem
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public bool IsCompleted { get; set; } = false;

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? DueDate { get; set; } // Ngày hết hạn (có thể null)

        public string Status
        {
            get
            {
                if (IsCompleted)
                {
                    return "Done";
                }
                else if (DueDate.HasValue && DueDate.Value < DateTime.UtcNow)
                {
                    return "False";
                }
                else
                {
                    return "Pending";
                }
            }
        }
    }
}