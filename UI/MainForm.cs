using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using InventorySystem.Exceptions;
using InventorySystem.Models;
using InventorySystem.Services;
using InventorySystem.Validation;
using InventorySystem.Generics;

namespace InventorySystem.UI
{
    //The main window of the Pharmacy Inventory Management System
    public class MainForm : Form
    {
        //Change this to false to start with an empty inventory
        private const bool UseSampleData = true;

        //The same classes we used in the console version
        private PharmacyItemService Inventory = new PharmacyItemService();
        private TransactionLog Log = new TransactionLog();
        private StockService Stock;

        //Main layout
        private Panel headerPanel;
        private Panel sidebar;
        private Panel contentPanel;
        private Button[] navButtons;
        private Panel itemsPage;
        private Panel stockPage;
        private Panel reportsPage;
        private Panel transactionsPage;

        //Items page
        private TextBox searchBox;
        private ComboBox sortByBox;
        private ComboBox sortOrderBox;
        private DataGridView itemsGrid;
        private TextBox idBox;
        private TextBox nameBox;
        private TextBox priceBox;
        private TextBox quantityBox;
        private ComboBox categoryBox;
        private bool loadingGrid = false;

        //Stock page
        private ComboBox stockItemBox;
        private Label currentStockLabel;
        private TextBox stockQuantityBox;

        //Reports page
        private Label totalItemsLabel;
        private Label totalValueLabel;
        private Label lowStockLabel;
        private Label outOfStockLabel;
        private ComboBox reportFilterBox;
        private DataGridView reportGrid;

        //Transactions page
        private DataGridView transactionsGrid;

        public MainForm()
        {
            Stock = new StockService(Inventory, Log);

            if (UseSampleData)
            {
                LoadSampleData();
            }

            BuildForm();
            ShowPage("items");
        }

        //Some sample medicines for testing (set UseSampleData to false to remove)
        private void LoadSampleData()
        {
            Inventory.AddItem(new PharmacyItem("MED-001", "Paracetamol 500mg Tablet", 3.50m, 100, "CAT-01"));
            Inventory.AddItem(new PharmacyItem("MED-002", "Amoxicillin 500mg Capsule", 12.00m, 4, "CAT-02"));
            Inventory.AddItem(new PharmacyItem("MED-003", "Cetirizine 10mg Tablet", 8.00m, 25, "CAT-03"));
            Inventory.AddItem(new PharmacyItem("VIT-001", "Vitamin C 500mg", 6.50m, 0, "CAT-04"));
            Inventory.AddItem(new PharmacyItem("MED-004", "Loperamide 2mg Capsule", 7.00m, 30, "CAT-05"));
            Inventory.AddItem(new PharmacyItem("AID-001", "Isopropyl Alcohol 70% 500ml", 85.00m, 3, "CAT-06"));

            Stock.AddStock("MED-003", 20);
            Stock.DeductStock("MED-001", 10);
        }

        // ===================== LAYOUT =====================

        private void BuildForm()
        {
            this.Text = "Pharmacy Inventory Management System";
            this.Size = new Size(1180, 720);
            this.MinimumSize = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Theme.Primary;
            this.Font = Theme.NormalFont;

            contentPanel = new Panel();
            contentPanel.Dock = DockStyle.Fill;
            contentPanel.BackColor = Theme.Primary;
            contentPanel.Padding = new Padding(15);

            sidebar = new Panel();
            sidebar.Dock = DockStyle.Left;
            sidebar.Width = 200;
            sidebar.BackColor = Theme.Secondary;

            headerPanel = new Panel();
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Height = 70;
            headerPanel.BackColor = Theme.Secondary;

            //Order matters for docking: Fill first, header last
            this.Controls.Add(contentPanel);
            this.Controls.Add(sidebar);
            this.Controls.Add(headerPanel);

            BuildHeader();
            BuildSidebar();

            itemsPage = BuildItemsPage();
            stockPage = BuildStockPage();
            reportsPage = BuildReportsPage();
            transactionsPage = BuildTransactionsPage();

            contentPanel.Controls.Add(itemsPage);
            contentPanel.Controls.Add(stockPage);
            contentPanel.Controls.Add(reportsPage);
            contentPanel.Controls.Add(transactionsPage);
        }

        private void BuildHeader()
        {
            Label title = new Label();
            title.Text = "Pharmacy Inventory Management System";
            title.Font = Theme.TitleFont;
            title.ForeColor = Theme.Primary;
            title.BackColor = Color.Transparent;
            title.AutoSize = true;
            title.Location = new Point(20, 10);

            Label subtitle = new Label();
            subtitle.Text = "Manage medicines, stock levels, and transactions";
            subtitle.Font = Theme.NormalFont;
            subtitle.ForeColor = Color.White;
            subtitle.BackColor = Color.Transparent;
            subtitle.AutoSize = true;
            subtitle.Location = new Point(22, 43);

            headerPanel.Controls.Add(title);
            headerPanel.Controls.Add(subtitle);
        }

        private void BuildSidebar()
        {
            navButtons = new Button[4];
            navButtons[0] = MakeNavButton("Items", "items", 20);
            navButtons[1] = MakeNavButton("Stock In / Out", "stock", 78);
            navButtons[2] = MakeNavButton("Reports", "reports", 136);
            navButtons[3] = MakeNavButton("Transactions", "transactions", 194);

            for (int i = 0; i < navButtons.Length; i++)
            {
                sidebar.Controls.Add(navButtons[i]);
            }
        }

        private Button MakeNavButton(string text, string page, int y)
        {
            Button button = Theme.MakeButton(text, 0, y, 200, 52, Theme.Secondary, Theme.Primary);
            button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.Padding = new Padding(22, 0, 0, 0);
            button.Tag = page;
            button.Click += new EventHandler(navButton_Click);
            return button;
        }

        private void navButton_Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            ShowPage(button.Tag.ToString());
        }

        //Shows one page and refreshes its data
        private void ShowPage(string page)
        {
            itemsPage.Visible = (page == "items");
            stockPage.Visible = (page == "stock");
            reportsPage.Visible = (page == "reports");
            transactionsPage.Visible = (page == "transactions");

            for (int i = 0; i < navButtons.Length; i++)
            {
                if (navButtons[i].Tag.ToString() == page)
                {
                    navButtons[i].BackColor = Theme.Accent;
                    navButtons[i].ForeColor = Color.White;
                }
                else
                {
                    navButtons[i].BackColor = Theme.Secondary;
                    navButtons[i].ForeColor = Theme.Primary;
                }
            }

            if (page == "items")
            {
                ResetItemsPage();
            }
            else if (page == "stock")
            {
                LoadStockCombo();
            }
            else if (page == "reports")
            {
                LoadReports();
            }
            else if (page == "transactions")
            {
                LoadTransactions();
            }
        }

        // ===================== ITEMS PAGE =====================

        private Panel BuildItemsPage()
        {
            Panel page = new Panel();
            page.Dock = DockStyle.Fill;
            page.BackColor = Theme.Primary;

            //Table of items (fills the rest of the page)
            itemsGrid = Theme.MakeGrid();
            AddColumns(itemsGrid, new string[] { "Item ID", "Item Name", "Price (PHP)", "Qty", "Category", "Status" });
            itemsGrid.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            itemsGrid.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            itemsGrid.SelectionChanged += new EventHandler(itemsGrid_SelectionChanged);

            //Search and sort bar (top)
            Panel toolbar = new Panel();
            toolbar.Dock = DockStyle.Top;
            toolbar.Height = 85;
            toolbar.BackColor = Theme.Primary;

            toolbar.Controls.Add(Theme.MakeLabel("Search item (ID or name)", 0, 8));
            searchBox = Theme.MakeTextBox(0, 32, 220);
            toolbar.Controls.Add(searchBox);

            Button searchButton = Theme.MakeButton("Search", 230, 29, 90, 30, Theme.Accent, Color.White);
            searchButton.Click += new EventHandler(searchButton_Click);
            toolbar.Controls.Add(searchButton);

            Button showAllButton = Theme.MakeButton("Show All", 326, 29, 90, 30, Theme.Secondary, Theme.Primary);
            showAllButton.Click += new EventHandler(showAllButton_Click);
            toolbar.Controls.Add(showAllButton);

            toolbar.Controls.Add(Theme.MakeLabel("Sort by", 450, 8));
            sortByBox = Theme.MakeComboBox(450, 32, 140);
            sortByBox.Items.Add("Name");
            sortByBox.Items.Add("Price");
            sortByBox.Items.Add("Stock quantity");
            sortByBox.Items.Add("Item ID");     
            sortByBox.SelectedIndex = 0;
            toolbar.Controls.Add(sortByBox);

            toolbar.Controls.Add(Theme.MakeLabel("Order", 600, 8));
            sortOrderBox = Theme.MakeComboBox(600, 32, 130);
            sortOrderBox.Items.Add("Ascending");
            sortOrderBox.Items.Add("Descending");
            sortOrderBox.SelectedIndex = 0;
            sortByBox.SelectedIndexChanged += new EventHandler(sortButton_Click);
            sortOrderBox.SelectedIndexChanged += new EventHandler(sortButton_Click);
            toolbar.Controls.Add(sortOrderBox);

            Button sortButton = Theme.MakeButton("Sort", 740, 29, 80, 30, Theme.Accent, Color.White);
            sortButton.Click += new EventHandler(sortButton_Click);
            toolbar.Controls.Add(sortButton);

            Button exportButton = Theme.MakeButton("Export Report", 826, 29, 105, 30, Theme.Secondary, Theme.Primary);
            exportButton.Click += new EventHandler(exportButton_Click);
            toolbar.Controls.Add(exportButton);

            //Item details panel (right side)
            Panel editPanel = new Panel();
            editPanel.Dock = DockStyle.Right;
            editPanel.Width = 290;
            editPanel.BackColor = Theme.PrimaryLight;

            Label editTitle = Theme.MakeLabel("Item Details", 15, 12);
            editTitle.Font = Theme.HeadingFont;
            editPanel.Controls.Add(editTitle);

            editPanel.Controls.Add(Theme.MakeLabel("Item ID", 15, 52));
            idBox = Theme.MakeTextBox(15, 74, 255);
            editPanel.Controls.Add(idBox);

            editPanel.Controls.Add(Theme.MakeLabel("Item name (brand/generic)", 15, 114));
            nameBox = Theme.MakeTextBox(15, 136, 255);
            editPanel.Controls.Add(nameBox);

            editPanel.Controls.Add(Theme.MakeLabel("Price (PHP)", 15, 176));
            priceBox = Theme.MakeTextBox(15, 198, 255);
            editPanel.Controls.Add(priceBox);

            editPanel.Controls.Add(Theme.MakeLabel("Initial quantity", 15, 238));
            quantityBox = Theme.MakeTextBox(15, 260, 255);
            editPanel.Controls.Add(quantityBox);

            editPanel.Controls.Add(Theme.MakeLabel("Category", 15, 300));
            categoryBox = Theme.MakeComboBox(15, 322, 255);
            categoryBox.DisplayMember = "Name";
            categoryBox.ValueMember = "Id";
            categoryBox.DataSource = Inventory.GetCategories();
            categoryBox.SelectedIndex = -1;
            editPanel.Controls.Add(categoryBox);

            Button addButton = Theme.MakeButton("Add Item", 15, 378, 125, 40, Theme.Accent, Color.White);
            addButton.Click += new EventHandler(addButton_Click);
            editPanel.Controls.Add(addButton);

            Button updateButton = Theme.MakeButton("Update", 145, 378, 125, 40, Theme.Accent, Color.White);
            updateButton.Click += new EventHandler(updateButton_Click);
            editPanel.Controls.Add(updateButton);

            Button deleteButton = Theme.MakeButton("Delete", 15, 428, 125, 40, Theme.Secondary, Theme.Primary);
            deleteButton.Click += new EventHandler(deleteButton_Click);
            editPanel.Controls.Add(deleteButton);

            Button clearButton = Theme.MakeButton("Clear", 145, 428, 125, 40, Theme.Secondary, Theme.Primary);
            clearButton.Click += new EventHandler(clearButton_Click);
            editPanel.Controls.Add(clearButton);

            Label hint = Theme.MakeLabel("Tip: click an item in the table to edit or delete it. Stock quantity is changed in the Stock In / Out page.", 15, 485);
            hint.AutoSize = false;
            hint.Size = new Size(255, 70);
            hint.Font = new Font("Segoe UI", 9F);
            editPanel.Controls.Add(hint);

            //Order matters for docking: Fill first, Top last
            page.Controls.Add(itemsGrid);
            page.Controls.Add(editPanel);
            page.Controls.Add(toolbar);

            return page;
        }

        private void ResetItemsPage()
        {
            searchBox.Text = "";
            sortByBox.SelectedIndex = 0;
            sortOrderBox.SelectedIndex = 0;
            ClearFields();
            LoadItemsGrid(Inventory.SortByName());
        }

        private void LoadItemsGrid(List<PharmacyItem> list)
        {
            loadingGrid = true;
            itemsGrid.Rows.Clear();

            foreach (PharmacyItem item in list)
            {
                int rowIndex = itemsGrid.Rows.Add(item.Id, item.Name, item.Price.ToString("N2"), item.Quantity,
                    Inventory.GetCategoryName(item.CategoryId), GetStatus(item));

                if (item.Quantity > 0 && !item.IsLowStock)
                {
                    itemsGrid.Rows[rowIndex].Cells[5].Style.ForeColor = Theme.Accent;
                }
                itemsGrid.Rows[rowIndex].Cells[5].Style.Font = Theme.BoldFont;
            }

            itemsGrid.ClearSelection();
            loadingGrid = false;
        }

        private string GetStatus(PharmacyItem item)
        {
            if (item.IsOutOfStock)
            {
                return "Out of stock";
            }

            if (item.IsLowStock)
            {
                return "Low stock";
            }

            return "In stock";
        }

        //When a row is clicked, show its details in the panel on the right
        private void itemsGrid_SelectionChanged(object sender, EventArgs e)
        {
            if (loadingGrid || itemsGrid.SelectedRows.Count == 0)
            {
                return;
            }

            string id = itemsGrid.SelectedRows[0].Cells[0].Value.ToString();
            PharmacyItem item = Inventory.Items.GetById(id);

            idBox.Text = item.Id;
            idBox.ReadOnly = true;
            nameBox.Text = item.Name;
            priceBox.Text = item.Price.ToString("0.00");
            quantityBox.Text = item.Quantity.ToString();
            quantityBox.Enabled = false;
            categoryBox.SelectedValue = item.CategoryId;
        }

        private void ClearFields()
        {
            idBox.Text = "";
            idBox.ReadOnly = false;
            nameBox.Text = "";
            priceBox.Text = "";
            quantityBox.Text = "";
            quantityBox.Enabled = true;
            categoryBox.SelectedIndex = -1;
            itemsGrid.ClearSelection();
        }

        private string GetSelectedCategoryId()
        {
            if (categoryBox.SelectedValue == null)
            {
                throw new InvalidInputException("Please select a category.");
            }

            return categoryBox.SelectedValue.ToString();
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (idBox.ReadOnly)
                {
                    throw new InvalidInputException("Click Clear first, then enter the details of the new item.");
                }

                string id = Validator.NormalizeItemId(idBox.Text);
                decimal price = ReadDecimal(priceBox.Text, "Price");
                int qty = ReadInt(quantityBox.Text, "Quantity");
                string categoryId = GetSelectedCategoryId();

                Inventory.AddItem(new PharmacyItem(id, nameBox.Text, price, qty, categoryId));
                ShowInfo("Item " + id + " added.");

                ResetItemsPage();
            }
            catch (InventoryException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void updateButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!idBox.ReadOnly)
                {
                    throw new InvalidInputException("Click an item in the table first.");
                }

                decimal price = ReadDecimal(priceBox.Text, "Price");
                string categoryId = GetSelectedCategoryId();

                Inventory.UpdateItem(idBox.Text, nameBox.Text, price, categoryId);
                ShowInfo("Item updated.");

                ResetItemsPage();
            }
            catch (InventoryException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (!idBox.ReadOnly)
                {
                    throw new InvalidInputException("Click an item in the table first.");
                }

                DialogResult answer = MessageBox.Show("Delete '" + nameBox.Text + "' (" + idBox.Text + ")?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (answer == DialogResult.Yes)
                {
                    Inventory.DeleteItem(idBox.Text);
                    ShowInfo("Item deleted.");
                    ResetItemsPage();
                }
            }
            catch (InventoryException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void searchButton_Click(object sender, EventArgs e)
        {
            try
            {
                List<PharmacyItem> results = Inventory.SearchByIdOrName(searchBox.Text);
                LoadItemsGrid(results);

                if (results.Count == 0)
                {
                    ShowInfo("No items found for '" + searchBox.Text.Trim() + "'.");
                }
            }
            catch (InventoryException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void showAllButton_Click(object sender, EventArgs e)
        {
            ResetItemsPage();
        }

        private void sortButton_Click(object sender, EventArgs e)
        {
            List<PharmacyItem> list;

            if (sortByBox.SelectedIndex == 1)
            {
                list = Inventory.SortByPrice();
            }
            else if (sortByBox.SelectedIndex == 2)
            {
                list = Inventory.SortByStock();
            }
            else if (sortByBox.SelectedIndex == 3)      
            {
                list = Inventory.SortById();
            }
            else
            {
                list = Inventory.SortByName();
            }

            //The sorted list is ascending, so reverse it for descending
            if (sortOrderBox.SelectedIndex == 1)
            {
                list.Reverse();
            }

            LoadItemsGrid(list);
        }

        private void exportButton_Click(object sender, EventArgs e)
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Filter = "Text file (*.txt)|*.txt";
            dialog.FileName = "inventory_report.txt";

            if (dialog.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                List<PharmacyItem> items = Inventory.SortByName();
                List<Category> categories = Inventory.GetCategories();
                LinkedList<InventoryTransaction> history = Log.GetHistory();

                string report = "INVENTORY REPORT - " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "\r\n\r\n"
                    + "ITEMS (" + GenericHelpers.CountAll(items) + ")\r\n" + GenericHelpers.BuildSummary(items) + "\r\n"
                    + "CATEGORIES (" + GenericHelpers.CountAll(categories) + ")\r\n" + GenericHelpers.BuildSummary(categories) + "\r\n"
                    + "TRANSACTIONS (" + GenericHelpers.CountAll(history) + ")\r\n" + GenericHelpers.BuildSummary(history);

                System.IO.File.WriteAllText(dialog.FileName, report);
                ShowInfo("Report saved.");
            }
            catch (System.IO.IOException ex)
            {
                ShowError("Could not save the report: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                ShowError("Could not save the report: " + ex.Message);
            }
        }

        // ===================== STOCK PAGE =====================

        private Panel BuildStockPage()
        {
            Panel page = new Panel();
            page.Dock = DockStyle.Fill;
            page.BackColor = Theme.Primary;

            Panel card = new Panel();
            card.BackColor = Theme.PrimaryLight;
            card.Location = new Point(0, 0);
            card.Size = new Size(560, 330);

            Label title = Theme.MakeLabel("Stock In / Stock Out", 20, 15);
            title.Font = Theme.HeadingFont;
            card.Controls.Add(title);

            card.Controls.Add(Theme.MakeLabel("Select item", 20, 62));
            stockItemBox = Theme.MakeComboBox(20, 86, 515);
            stockItemBox.SelectedIndexChanged += new EventHandler(stockItemBox_SelectedIndexChanged);
            card.Controls.Add(stockItemBox);

            currentStockLabel = Theme.MakeLabel("Current stock: -", 20, 130);
            currentStockLabel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            card.Controls.Add(currentStockLabel);

            card.Controls.Add(Theme.MakeLabel("Quantity", 20, 175));
            stockQuantityBox = Theme.MakeTextBox(20, 199, 200);
            card.Controls.Add(stockQuantityBox);

            Button addStockButton = Theme.MakeButton("+ Add Stock", 20, 250, 245, 45, Theme.Accent, Color.White);
            addStockButton.Click += new EventHandler(addStockButton_Click);
            card.Controls.Add(addStockButton);

            Button deductStockButton = Theme.MakeButton("- Deduct Stock", 290, 250, 245, 45, Theme.Secondary, Theme.Primary);
            deductStockButton.Click += new EventHandler(deductStockButton_Click);
            card.Controls.Add(deductStockButton);

            page.Controls.Add(card);
            return page;
        }

        //Fills the item list and keeps the old selection if possible
        private void LoadStockCombo()
        {
            string selectedId = "";

            if (stockItemBox.SelectedItem != null)
            {
                selectedId = ((PharmacyItem)stockItemBox.SelectedItem).Id;
            }

            List<PharmacyItem> list = Inventory.SortByName();
            stockItemBox.DataSource = list;
            stockItemBox.SelectedIndex = -1;

            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Id == selectedId)
                {
                    stockItemBox.SelectedIndex = i;
                }
            }

            UpdateStockLabel();
        }

        private void UpdateStockLabel()
        {
            if (stockItemBox.SelectedItem == null)
            {
                currentStockLabel.Text = "Current stock: -";
                return;
            }

            PharmacyItem item = (PharmacyItem)stockItemBox.SelectedItem;
            currentStockLabel.Text = "Current stock: " + item.Quantity + "  (" + GetStatus(item) + ")";
        }

        private void stockItemBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateStockLabel();
        }

        private PharmacyItem GetSelectedStockItem()
        {
            if (stockItemBox.SelectedItem == null)
            {
                throw new InvalidInputException("Please select an item.");
            }

            return (PharmacyItem)stockItemBox.SelectedItem;
        }

        private void addStockButton_Click(object sender, EventArgs e)
        {
            try
            {
                PharmacyItem item = GetSelectedStockItem();
                int qty = ReadInt(stockQuantityBox.Text, "Quantity");

                Stock.AddStock(item.Id, qty);
                ShowInfo("Added " + qty + " to " + item.Name + ".");

                stockQuantityBox.Text = "";
                LoadStockCombo();
            }
            catch (InventoryException ex)
            {
                ShowError(ex.Message);
            }
        }

        private void deductStockButton_Click(object sender, EventArgs e)
        {
            try
            {
                PharmacyItem item = GetSelectedStockItem();
                int qty = ReadInt(stockQuantityBox.Text, "Quantity");

                Stock.DeductStock(item.Id, qty);

                if (item.IsOutOfStock)
                {
                    ShowInfo("Deducted " + qty + " from " + item.Name + ". The item is now OUT OF STOCK.");
                }
                else if (item.IsLowStock)
                {
                    ShowInfo("Deducted " + qty + " from " + item.Name + ". Warning: LOW STOCK (" + item.Quantity + " left).");
                }
                else
                {
                    ShowInfo("Deducted " + qty + " from " + item.Name + ".");
                }

                stockQuantityBox.Text = "";
                LoadStockCombo();
            }
            catch (InventoryException ex)
            {
                ShowError(ex.Message);
            }
        }

        // ===================== REPORTS PAGE =====================

        private Panel BuildReportsPage()
        {
            Panel page = new Panel();
            page.Dock = DockStyle.Fill;
            page.BackColor = Theme.Primary;

            reportGrid = Theme.MakeGrid();
            AddColumns(reportGrid, new string[] { "Item ID", "Item Name", "Price (PHP)", "Qty", "Category", "Total Value (PHP)" });
            reportGrid.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            reportGrid.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            reportGrid.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            Panel top = new Panel();
            top.Dock = DockStyle.Top;
            top.Height = 160;
            top.BackColor = Theme.Primary;

            totalItemsLabel = MakeCard(top, "Total Items", 0);
            totalValueLabel = MakeCard(top, "Total Inventory Value", 225);
            lowStockLabel = MakeCard(top, "Low Stock Items", 450);
            outOfStockLabel = MakeCard(top, "Out of Stock Items", 675);

            top.Controls.Add(Theme.MakeLabel("Show", 0, 122));
            reportFilterBox = Theme.MakeComboBox(50, 118, 230);
            reportFilterBox.Items.Add("All items");
            reportFilterBox.Items.Add("Available (in stock)");
            reportFilterBox.Items.Add("Low stock");
            reportFilterBox.Items.Add("Out of stock");
            reportFilterBox.SelectedIndex = 0;
            reportFilterBox.SelectedIndexChanged += new EventHandler(reportFilterBox_SelectedIndexChanged);
            top.Controls.Add(reportFilterBox);

            page.Controls.Add(reportGrid);
            page.Controls.Add(top);
            return page;
        }

        //Makes one summary card and returns the label that shows its number
        private Label MakeCard(Panel parent, string title, int x)
        {
            Panel card = new Panel();
            card.BackColor = Theme.Secondary;
            card.Location = new Point(x, 5);
            card.Size = new Size(215, 95);

            Panel bar = new Panel();
            bar.BackColor = Theme.Accent;
            bar.Dock = DockStyle.Left;
            bar.Width = 8;

            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.ForeColor = Theme.Primary;
            titleLabel.BackColor = Color.Transparent;
            titleLabel.Font = Theme.NormalFont;
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(22, 12);

            Label valueLabel = new Label();
            valueLabel.Text = "0";
            valueLabel.ForeColor = Color.White;
            valueLabel.BackColor = Color.Transparent;
            valueLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            valueLabel.AutoSize = true;
            valueLabel.Location = new Point(20, 42);

            card.Controls.Add(bar);
            card.Controls.Add(titleLabel);
            card.Controls.Add(valueLabel);
            parent.Controls.Add(card);

            return valueLabel;
        }

        private void LoadReports()
        {
            totalItemsLabel.Text = Inventory.TotalItems().ToString();
            totalValueLabel.Text = "PHP " + Inventory.TotalInventoryValue().ToString("N2");
            lowStockLabel.Text = Inventory.LowStock().Count.ToString();
            outOfStockLabel.Text = Inventory.OutOfStock().Count.ToString();

            LoadReportGrid();
        }

        private void LoadReportGrid()
        {
            List<PharmacyItem> list;

            if (reportFilterBox.SelectedIndex == 1)
            {
                list = Inventory.InStock();
            }
            else if (reportFilterBox.SelectedIndex == 2)
            {
                list = Inventory.LowStock();
            }
            else if (reportFilterBox.SelectedIndex == 3)
            {
                list = Inventory.OutOfStock();
            }
            else
            {
                list = Inventory.SortByName();
            }

            reportGrid.Rows.Clear();

            foreach (PharmacyItem item in list)
            {
                reportGrid.Rows.Add(item.Id, item.Name, item.Price.ToString("N2"), item.Quantity,
                    Inventory.GetCategoryName(item.CategoryId), item.TotalValue.ToString("N2"));
            }

            reportGrid.ClearSelection();
        }

        private void reportFilterBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadReportGrid();
        }

        // ===================== TRANSACTIONS PAGE =====================

        private Panel BuildTransactionsPage()
        {
            Panel page = new Panel();
            page.Dock = DockStyle.Fill;
            page.BackColor = Theme.Primary;

            transactionsGrid = Theme.MakeGrid();
            AddColumns(transactionsGrid, new string[] { "Transaction ID", "Date and Time", "Type", "Item ID", "Item Name", "Quantity" });
            transactionsGrid.Columns[5].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            Panel top = new Panel();
            top.Dock = DockStyle.Top;
            top.Height = 45;
            top.BackColor = Theme.Primary;

            Label title = Theme.MakeLabel("Transaction History (newest first)", 0, 5);
            title.Font = Theme.HeadingFont;
            top.Controls.Add(title);

            page.Controls.Add(transactionsGrid);
            page.Controls.Add(top);
            return page;
        }

        private void LoadTransactions()
        {
            transactionsGrid.Rows.Clear();

            foreach (InventoryTransaction t in Log.GetHistory())
            {
                string itemName = "(deleted item)";

                if (Inventory.Items.Exists(t.ItemId))
                {
                    itemName = Inventory.Items.GetById(t.ItemId).Name;
                }

                //Insert at the top so the newest transaction is first
                transactionsGrid.Rows.Insert(0, t.Id, t.Date.ToString("yyyy-MM-dd HH:mm"), t.GetTransactionType(), t.ItemId, itemName, t.Quantity);

                if (t.GetTransactionType() == "STOCK-IN")
                {
                    transactionsGrid.Rows[0].Cells[2].Style.ForeColor = Theme.Accent;
                }

                transactionsGrid.Rows[0].Cells[2].Style.Font = Theme.BoldFont;
            }

            transactionsGrid.ClearSelection();
        }

        // ===================== HELPERS =====================

        private void AddColumns(DataGridView grid, string[] headers)
        {
            for (int i = 0; i < headers.Length; i++)
            {
                DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
                column.HeaderText = headers[i];
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                grid.Columns.Add(column);
            }
        }

        private int ReadInt(string text, string fieldName)
        {
            try
            {
                return Convert.ToInt32(text);
            }
            catch (FormatException)
            {
                throw new InvalidInputException(fieldName + " must be a whole number.");
            }
            catch (OverflowException)
            {
                throw new InvalidInputException(fieldName + " is too big.");
            }
        }

        private decimal ReadDecimal(string text, string fieldName)
        {
            try
            {
                return Convert.ToDecimal(text);
            }
            catch (FormatException)
            {
                throw new InvalidInputException(fieldName + " must be a valid number.");
            }
            catch (OverflowException)
            {
                throw new InvalidInputException(fieldName + " is too big.");
            }
        }

        private void ShowInfo(string message)
        {
            MessageBox.Show(message, "Pharmacy Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ShowError(string message)
        {
            MessageBox.Show(message, "Pharmacy Inventory", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
