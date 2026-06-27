using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPFCourseWork.Models;

namespace WPFCourseWork.Interfaces
{
    public interface IContract
    {
        string ID { get; }
        Laboratory Laboratory { get; }
        IMedInstitutClient Client { get; }
        DateTime StartDate { get; }
        DateTime? EndDate { get; }
        bool IsActive { get; }
    }
}
