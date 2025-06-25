using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ClosedXML.Excel;

namespace QuickerLoad.Services
{
    public interface IExcelService
    {
        void ExportToExcel(DataTable data, string filePath);

        DataTable ReadExcelToDataTable(string filePath);
    }
}