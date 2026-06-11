using MySql.Data.MySqlClient;
using System.Data;
using System.Globalization;
using System.Text;
using System.Windows.Forms.DataVisualization.Charting;
using Excel = Microsoft.Office.Interop.Excel;
using System.Configuration;

namespace stockStock
{

    public partial class Form1 : Form
    {
        private Dictionary<string, Dictionary<string, double>> quarterlyFinancialData;


        private List<StockData> stockDataList = null;
        private int intCount = 0;
        private int intCount2 = 0;
        private bool isConsolidatedView = true;

        public Form1()
        {
            InitializeComponent();
            checkedListBox1.ItemCheck += checkedListBox1_ItemCheck;
            btnNext.Click += btnNext_Click;
            btnPrevious.Click += btnPrevious_Click;
            btnSelect.Click += btnSelect_Click;
            btnPrint.Click += btnPrint_Click;
            btnToggleView.Click += btnToggleView_Click;
            lblStockName.Click += lblStockName_Click;
            this.KeyDown += Form1_KeyDown;

        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == System.Windows.Forms.Keys.D)
            {
                btnNext_Click(sender, e);
            }
            if (e.KeyCode == System.Windows.Forms.Keys.A)
            {
                btnPrevious_Click(sender, e);
            }
            if (e.KeyCode == System.Windows.Forms.Keys.Q)
            {
                btnSelect_Click(sender, e);
            }
            if (e.KeyCode == System.Windows.Forms.Keys.R)
            {
                btn_Read_ATH_Excel(sender, e);
            }
            if (e.KeyCode == System.Windows.Forms.Keys.P)
            {
                btnPrint_Click(sender, e);
            }
            if (e.KeyCode == System.Windows.Forms.Keys.V)
            {
                btnToggleView_Click(sender, e);
            }
            if (e.KeyCode == System.Windows.Forms.Keys.C)
            {
                lblStockName_Click(sender, e);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            addcolumn(dataGridView1);
            addcolumn(dataGridView2);
            addcolumn(dataGridView3);
            addcolumn(dataGridView4);
        }

        // Event handler for stock item clicked
        private void checkedListBox1_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (e.NewValue == CheckState.Checked)
            {
                string selectedStock = checkedListBox1.Items[e.Index].ToString();
                StockData selectedStockFromStockData = stockDataList[e.Index];
                // Fetch stock data once and reuse it
                DataSet stockData = ConnectMySql($"SELECT * FROM p2stocks.stocks WHERE stockedge_name = '{selectedStock}'");

                if (stockData.Tables.Count > 0 && stockData.Tables[0].Rows.Count > 0)
                {
                    DataRow stockRow = stockData.Tables[0].Rows[0];
                    lblStockName.Text = stockRow["stock_name"].ToString();
                    lblstockInfo.Text = $"Sector: {selectedStockFromStockData.Sector} |" +
                        $" ATH: {selectedStockFromStockData.ATH} | Price: {selectedStockFromStockData.Price} | Change: {selectedStockFromStockData.PercentageChange}";
                    if (selectedStockFromStockData.PercentageChange.StartsWith("▲"))
                    {
                        lblstockInfo.ForeColor = Color.LightGreen;
                    }
                    else if (selectedStockFromStockData.PercentageChange.StartsWith("▼"))
                    {
                        lblstockInfo.ForeColor = Color.Red;
                    }
                    dataGridView1.DataSource = null;
                    dataGridView2.DataSource = null;
                    dataGridView3.DataSource = null;
                    dataGridView4.DataSource = null;

                    RefreshData(stockRow);
                }
                else
                {
                    lblStockName.Text = "Stock Not Found";
                    lblstockInfo.Text = "";
                    dataGridView1.DataSource = null;
                    dataGridView2.DataSource = null;
                    dataGridView3.DataSource = null;
                    dataGridView4.DataSource = null;
                }
                AddChartColumnsToDataGridViews();
            }
        }

        private void RefreshData(DataRow stockRow)
        {
            if (isConsolidatedView)
            {
                FetchAndDisplayConsolidatedData(stockRow);
            }
            else
            {
                FetchAndDisplayStandaloneData(stockRow);
            }
        }

        private void FetchAndDisplayConsolidatedData(DataRow stockRow)
        {
            // Fetch results and profit & loss data using the stock ID
            int stockId = Convert.ToInt32(stockRow["stock_id"]);
            DataTable resultsData = ConnectMySql($"SELECT * FROM p2stocks.results WHERE stock_id = {stockId}").Tables[0];
            DataTable profitLossData = ConnectMySql($"SELECT * FROM p2stocks.profit_and_loss WHERE stock_id = {stockId}").Tables[0];
            DataTable balanceSheetData = ConnectMySql($"SELECT * FROM p2stocks.balance_sheet WHERE stock_id = {stockId}").Tables[0];
            DataTable shareholdingPatternData = ConnectMySql($"SELECT * FROM p2stocks.shareholding_pattern WHERE stock_id = {stockId}").Tables[0];

            // Transpose and bind the data to DataGridViews
            BindTransposedData(dataGridView1, resultsData, "qresults_id");
            BindTransposedData(dataGridView2, profitLossData, "months_year");
            BindTransposedData(dataGridView3, balanceSheetData, "months_year");
            BindTransposedData(dataGridView4, shareholdingPatternData, "months_year");

        }

        private void FetchAndDisplayStandaloneData(DataRow stockRow)
        {
            // Fetch results and profit & loss data using the stock ID
            int stockId = Convert.ToInt32(stockRow["stock_id"]);
            DataTable resultsData = ConnectMySql($"SELECT * FROM p2stocks.results_standalone WHERE stock_id = {stockId}").Tables[0];
            DataTable profitLossData = ConnectMySql($"SELECT * FROM p2stocks.profit_and_loss_standalone WHERE stock_id = {stockId}").Tables[0];
            DataTable balanceSheetData = ConnectMySql($"SELECT * FROM p2stocks.balance_sheet_standalone WHERE stock_id = {stockId}").Tables[0];
            DataTable shareholdingPatternData = ConnectMySql($"SELECT * FROM p2stocks.shareholding_pattern_standalone WHERE stock_id = {stockId}").Tables[0];

            // Transpose and bind the data to DataGridViews
            BindTransposedData(dataGridView1, resultsData, "qresults_id");
            BindTransposedData(dataGridView2, profitLossData, "months_year");
            BindTransposedData(dataGridView3, balanceSheetData, "months_year");
            BindTransposedData(dataGridView4, shareholdingPatternData, "months_year");

        }

        private void BindTransposedData(DataGridView dataGridView, DataTable sourceData, string pivotColumn)
        {
            // Transpose the data and bind it to the DataGridView
            DataTable transposedDataTable = TransposeDataTable(sourceData, pivotColumn);
            dataGridView.DataSource = transposedDataTable.Rows.Count > 0 ? transposedDataTable : null;
        }
        private void addcolumn(DataGridView dataGridView)
        {
            // Create a new column for the chart
            DataGridViewImageColumn chartColumn = new DataGridViewImageColumn();
            chartColumn.HeaderText = "Chart";
            chartColumn.Name = "ChartColumn";

            // Add the column to the DataGridView
            dataGridView.Columns.Add(chartColumn);
        }
        private void AddChartColumn(DataGridView dataGridView)
        {
            // Specify the desired width and height for the chart
            int chartWidth = 100;
            int chartHeight = 50;

            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                // Create a new Chart object
                Chart chart = new Chart();

                // Set the size of the chart
                chart.Size = new Size(chartWidth, chartHeight);

                // Create a chart area
                ChartArea chartArea = new ChartArea();
                chart.ChartAreas.Add(chartArea);

                // Iterate through columns to add data points
                for (int i = 2; i < dataGridView.Columns.Count; i++) // Start from 1 to skip the first column
                {
                    DataGridViewCell cell = row.Cells[i];

                    // Exclude the chart column and cells with null values
                    if (cell.ColumnIndex != dataGridView.Columns["ChartColumn"].Index && cell.Value != null && cell.Value != DBNull.Value)
                    {
                        // Add data points to the series
                        Series series = new Series();
                        double value;
                        if (double.TryParse(cell.Value.ToString(), out value))
                        {
                            series.Points.AddY(value);
                            series.ChartType = SeriesChartType.Column;
                            series["PointWidth"] = "2"; // Adjust the width of the bars here (e.g., "1" for default width, "2" for double width)
                            chart.Series.Add(series);
                        }
                        else
                        {
                            // Handle parsing errors
                            MessageBox.Show($"Error parsing value in row {row.Index}, column {cell.ColumnIndex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }

                // Hide axis labels and tick marks
                chartArea.AxisX.Enabled = AxisEnabled.False;
                chartArea.AxisY.Enabled = AxisEnabled.False;

                // Render the chart to a bitmap
                MemoryStream stream = new MemoryStream();
                chart.SaveImage(stream, ChartImageFormat.Bmp);
                Bitmap chartImage = new Bitmap(stream);

                // Set the chart image to the corresponding cell in the chart column
                row.Cells["ChartColumn"].Value = chartImage;
            }
        }

        // Call this method after populating your DataGridViews with data
        private void AddChartColumnsToDataGridViews()
        {
            AddChartColumn(dataGridView1);
            AddChartColumn(dataGridView2);
            AddChartColumn(dataGridView3);
            AddChartColumn(dataGridView4);
        }

        public DataTable TransposeDataTable(DataTable inputTable, string pivotColumn)
        {
            DataTable outputTable = new DataTable();

            // Add column for the stock names
            outputTable.Columns.Add("Metric");

            // Extract unique pivot values and sort them chronologically, excluding "TTM"
            var pivotValues = inputTable.AsEnumerable()
                                         .Select(row => row[pivotColumn].ToString())
                                         .Where(pivot => pivot != "TTM")
                                         .Distinct()
                                         .OrderBy(pivot =>
                                         {
                                             if (DateTime.TryParseExact(pivot, "MMM yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                                                 return date;
                                             else
                                                 return DateTime.MaxValue; // For values not parseable as dates
                                         });

            // Add sorted pivot values as columns
            foreach (var pivot in pivotValues)
            {
                outputTable.Columns.Add(pivot);
            }

            // Add "TTM" column at the end if present
            if (inputTable.AsEnumerable().Any(row => row[pivotColumn].ToString() == "TTM"))
            {
                outputTable.Columns.Add("TTM");
            }

            // Transpose data
            foreach (DataColumn col in inputTable.Columns)
            {
                if (col.ColumnName != pivotColumn && col.ColumnName != "sr_no" && col.ColumnName != "stock_id" && col.ColumnName != "date")
                {
                    DataRow newRow = outputTable.NewRow();
                    newRow["Metric"] = col.ColumnName;

                    foreach (DataRow row in inputTable.Rows)
                    {
                        newRow[row[pivotColumn].ToString()] = row[col.ColumnName];
                    }

                    outputTable.Rows.Add(newRow);
                }
            }

            return outputTable;
        }


        // Event handler for Next button
        // Event handler for Next button
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex < checkedListBox1.Items.Count - 1)
            {
                checkedListBox1.SelectedIndex++;
                // Simulate a click event to fetch and display data for the selected stock
                checkedListBox1_ItemCheck(sender, new ItemCheckEventArgs(checkedListBox1.SelectedIndex, CheckState.Checked, CheckState.Checked));
            }
        }


        // Event handler for Previous button
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex > 0)
            {
                checkedListBox1.SelectedIndex--;
                // Simulate a click event to fetch and display data for the selected stock
                checkedListBox1_ItemCheck(sender, new ItemCheckEventArgs(checkedListBox1.SelectedIndex, CheckState.Checked, CheckState.Checked));
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (checkedListBox1.SelectedIndex >= 0 && checkedListBox1.SelectedIndex < checkedListBox1.Items.Count)
            {
                checkedListBox1.SetItemChecked(checkedListBox1.SelectedIndex, true); // Check the item at currentIndex
            }
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            // Prepare the message content
            StringBuilder message = new StringBuilder();
            // message.AppendLine("Selected Stocks:");
            foreach (var item in checkedListBox1.CheckedItems)
            {
                message.AppendLine(item.ToString());
            }

            // Create and configure a TextBox control
            TextBox textBox = new TextBox();
            textBox.Multiline = true;
            textBox.ReadOnly = true;
            textBox.ScrollBars = ScrollBars.Vertical;

            textBox.Dock = DockStyle.Fill; // Fill the entire client area of the form
            textBox.Text = message.ToString();

            // Create and configure a Form to host the TextBox
            Form form = new Form();
            form.Text = "Selected Stocks";
            form.Size = new Size(400, 300); // Adjust the form size as needed
            form.Controls.Add(textBox);

            // Show the Form as a dialog
            form.ShowDialog();
        }

        private void btnToggleView_Click(object sender, EventArgs e)
        {
            isConsolidatedView = !isConsolidatedView;
            btnToggleView.Text = isConsolidatedView ? "View Standalone" : "View Consolidated";
            checkedListBox1_ItemCheck(sender, new ItemCheckEventArgs(checkedListBox1.SelectedIndex, CheckState.Checked, CheckState.Checked));
        }

        private void lblStockName_Click(object sender, EventArgs e)
        {
            //Label label = (Label)sender; // Cast sender to Label
            string labelText = lblStockName.Text; // Get the text of the label

            // Set the label text to the clipboard
            Clipboard.SetText(labelText);
        }


        public DataSet ConnectMySql(string query)
        {
            string? connectionString = ConfigurationManager.ConnectionStrings["MySqlConnection"].ConnectionString; ;
            DataSet dataSet = new DataSet();
            try
            {
                //connectionString = "server=localhost;database=p2stocks;uid=root;password=root;";
                using (MySqlConnection connection = new MySqlConnection(connectionString))
                {
                    //connection.Open();
                    //MySqlCommand command = new MySqlCommand(query, connection);
                    //MySqlDataReader reader = command.ExecuteReader();

                    using (MySqlDataAdapter dataAdapter = new MySqlDataAdapter(query, connection))
                    {
                        dataAdapter.Fill(dataSet);
                    }

                }
                return dataSet;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            finally
            {
                connectionString = null;
                dataSet = null;
            }
        }

        private void btn_Read_ATH_Excel(object sender, EventArgs e)
        {
            Excel.Application excelApp = null;
            Excel.Workbook workbook = null;
            // Specify the path to your Excel file
            string excelFilePath = "F:\\AllCodes\\s_eclipse-workspace\\stock\\data\\18_11_2024.xlsx";

            // Specify the sheet name
            string sheetName = "Sheet1";
            stockDataList = new List<StockData>();
            try
            {
                // Create Excel application and workbook
                excelApp = new Excel.Application();
                workbook = excelApp.Workbooks.Open(excelFilePath);
                // Get the specified sheet
                Excel.Worksheet sheet = (Excel.Worksheet)workbook.Sheets[sheetName];

                // Get the used range of the sheet
                Excel.Range usedRange = sheet.UsedRange;

                // Clear previous data in the list
                //stockDataList.Clear();
                int row = 1;
                // Iterate through rows (assuming stock name is in column A, price in column B, and %change in column C)
                for (row = 1; row <= usedRange.Rows.Count; row++)
                {
                    StockData stock = new StockData();

                    stock.SerialNumber = row - 1; // Assuming row 2 corresponds to serial number 1, row 3 to serial number 2, and so on
                    stock.StockName = (usedRange.Cells[row, 1] as Excel.Range)?.Value?.ToString() ?? "";//usedRange.Cells[row, 1].ToString(),
                    stock.Sector = (usedRange.Cells[row, 2] as Excel.Range)?.Value?.ToString() ?? "";
                    stock.ATH = Convert.ToDouble(usedRange.Cells[row, 3].Value);
                    stock.Price = Convert.ToDouble(usedRange.Cells[row, 4].Value);
                    // stock.PercentageChange = Convert.ToDouble(Regex.Replace((usedRange.Cells[row, 5].Value.ToString()), @"[^\d.]", ""));
                    stock.PercentageChange = (usedRange.Cells[row, 5] as Excel.Range)?.Value?.ToString() ?? "";
                    // Convert the remaining string to double

                    checkedListBox1.Items.Add((usedRange.Cells[row, 1] as Excel.Range)?.Value?.ToString() ?? "");

                    stockDataList.Add(stock);
                    //textBox3.Text = $"{stockDataList.Count
                }

                MessageBox.Show($"All {row - 1} stocks fetched!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Display the data (you can customize this part based on your UI)
                //foreach (StockData stock in stockDataList)
                //{
                //    textBox1.Text += $"Serial: {stock.SerialNumber}, Stock: {stock.StockName}, Price: {stock.Price}, % Change: {stock.PercentageChange}\r\n";
                //}

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //throw new Exception(ex.Message);
            }
            finally
            {
                // Close Excel workbook and application
                workbook?.Close(false);
                excelApp?.Quit();

                // Release COM objects
                System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);
            }

        }
    }
    public class StockData
    {
        public int SerialNumber { get; set; }
        public string? StockName { get; set; }
        public string Sector { get; set; }
        public double ATH { get; set; }
        public double Price { get; set; }
        public string PercentageChange { get; set; }
    }
}
