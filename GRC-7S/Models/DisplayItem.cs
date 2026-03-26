using GPMVVM.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GRC7S.Models;
public class DisplayItem:ObservableObject
{
    public string Name
    {
        get => Get<string>();
        set => Set(value);
    }

    public string Value
    {
        get => Get<string>();
        set => Set(value);
    }


}
