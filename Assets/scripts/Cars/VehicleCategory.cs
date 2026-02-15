using System.ComponentModel;

namespace Cars
{
    public enum VehicleCategory
    {
        [Description("Легковые")]
        B,

        [Description("Грузовые")]
        C,

        [Description("Автобусы")]
        D,

        [Description("Прицепы к легковым")]
        BE,

        [Description("Прицепы к грузовым")]
        CE
    }
}