using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerFitess.BLL.Dtos.ActivityLogDTO
{
    public class ActivityFilter
    {
        public string? Kind { get; set; }
        public string? UserId { get; set; }
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
    }


    public record ActivityLogDto
    (
        int Id,
        string Kind,
        string Text,
        string? UserName,
        DateTime Date
    );


    public record PagedResult<T>
    (  IEnumerable<T> Items,
        int Total, 
        int Page,
        int PageSize
    );
}
