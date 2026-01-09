using System.ComponentModel.DataAnnotations;

namespace demo2.ViewModels;

public class XuatHangCreateVm
{
    [Required]
    public string Makh { get; set; } = "";

    [Required]
    public string Manv { get; set; } = "";

    public List<XuatXeItemVm> XeItems { get; set; } = new();
    public List<XuatPtItemVm> PtItems { get; set; } = new();
}

public class XuatXeItemVm
{
    [Required] public string Maxe { get; set; } = "";
    [Range(1, 999999)] public int Soluong { get; set; }
    [Range(0, double.MaxValue)] public decimal Dongiaban { get; set; }
}

public class XuatPtItemVm
{
    [Required] public string Mapt { get; set; } = "";
    [Range(1, 999999)] public int Soluong { get; set; }
    [Range(0, double.MaxValue)] public decimal Dongiaban { get; set; }
}
