using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickerLoad.Services
{
    public class ExcelService : IExcelService
    {
        /// <summary>
        /// 将DataTable数据导出到Excel文件
        /// </summary>
        /// <param name="data"></param>
        /// <param name="filePath"></param>
        public void ExportToExcel(DataTable data, string filePath)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Data");
                // 添加抬头
                worksheet.Cell(1, 1).Value = "埃森特科技苏州有限公司机组测试报告";
                worksheet.Cell(1, 1).Style.Font.FontName = "微软雅黑"; // 设置字体
                worksheet.Cell(1, 1).Style.Font.FontSize = 26; // 设置字体大小
                worksheet.Cell(1, 1).Style.Font.Bold = true; // 设置字体为粗体
                worksheet.Cell(1, 1).Style.Font.FontColor = XLColor.Blue; // 设置字体颜色
                worksheet.Cell(1, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center; // 居中对齐
                                                                                                      // 确定合并范围，假设DataTable列数不为0
                int columnCount = data.Columns.Count;
                if (columnCount > 0)
                {
                    worksheet.Range(1, 1, 1, columnCount).Merge(); // 合并A1到最后一列
                }

                // 将DataTable数据加载到Excel
                worksheet.Cell(2, 1).InsertTable(data);

                // 设置样式
                worksheet.Style.Font.FontName = "Arial";
                worksheet.Style.Font.FontSize = 11;
                worksheet.Columns().AdjustToContents(); // 自动调整列宽
                worksheet.Rows().AdjustToContents(); // 自动调整行高
                for (int row = 2; row <= data.Rows.Count + 1; row++) // 从第二行开始
                {
                    worksheet.Cell(row, 2).Style.DateFormat.Format = "yyyy-MM-dd HH:mm:ss";
                }
                workbook.SaveAs(filePath);
                // 检查文件是否存在，并尝试打开
                if (File.Exists(filePath))
                {
                    Process.Start(new ProcessStartInfo(filePath)
                    {
                        UseShellExecute = true // 使用系统默认的应用打开文件
                    });
                }
            }
        }

        /// <summary>
        /// 将Excel文件读取到DataTable数据
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public DataTable ReadExcelToDataTable(string filePath)
        {
            var dataTable = new DataTable();

            using (var workbook = new XLWorkbook(filePath))
            {
                var worksheet = workbook.Worksheets.First();

                // 添加列名 (表头)
                foreach (var headerCell in worksheet.Row(1).CellsUsed())
                {
                    dataTable.Columns.Add(headerCell.GetString());
                }

                // 添加数据行
                foreach (var row in worksheet.RowsUsed().Skip(1)) // 跳过表头
                {
                    var dataRow = dataTable.NewRow();
                    for (int i = 0; i < dataTable.Columns.Count; i++)
                    {
                        dataRow[i] = row.Cell(i + 1).GetValue<string>(); // 获取单元格内容
                    }
                    dataTable.Rows.Add(dataRow);
                }
            }

            return dataTable;
        }
    }
}