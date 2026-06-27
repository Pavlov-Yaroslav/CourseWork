using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPFCourseWork.Enums;

namespace WPFCourseWork.Interfaces
{
    public interface ILaboratory
    {
        LabProfileType ProfileType { get; }
        List<IStaff> Staff { get; }
    }
}
