namespace QLBanMayViTinh.Interfaces
{
    public interface IExportable
    {
        bool ExportToExcel(string filePath, out string error);
    }
}

