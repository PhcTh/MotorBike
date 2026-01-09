using System.ComponentModel.DataAnnotations;

namespace demo2.ViewModels;

public class NhapHangCreateVm
{
    [Required]
    public string Manv { get; set; } = "";

    public string? Loainhap { get; set; }
    public string? Ghichu { get; set; }

    // nhiều dòng xe / phụ tùng
    public List<NhapXeItemVm> XeItems { get; set; } = new();
    public List<NhapPtItemVm> PtItems { get; set; } = new();
}

public class NhapXeItemVm
{
    [Required] public string Maxe { get; set; } = "";
    [Range(1, 999999)] public int Soluong { get; set; }
    [Range(0, double.MaxValue)] public decimal Dongianhap { get; set; }
}

public class NhapPtItemVm
{
    [Required] public string Mapt { get; set; } = "";
    [Range(1, 999999)] public int Soluong { get; set; }
    [Range(0, double.MaxValue)] public decimal Dongianhap { get; set; }
}
