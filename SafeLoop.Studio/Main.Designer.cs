
namespace SafeLoop.Studio
{
    partial class Main
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.ListViewGroup listViewGroup1 = new System.Windows.Forms.ListViewGroup("General", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup2 = new System.Windows.Forms.ListViewGroup("Loop", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup3 = new System.Windows.Forms.ListViewGroup("Bolus", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup4 = new System.Windows.Forms.ListViewGroup("Carbs", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup5 = new System.Windows.Forms.ListViewGroup("Basal", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup6 = new System.Windows.Forms.ListViewGroup("Glycogen", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup7 = new System.Windows.Forms.ListViewGroup("Statistics", System.Windows.Forms.HorizontalAlignment.Left);
            System.Windows.Forms.ListViewGroup listViewGroup8 = new System.Windows.Forms.ListViewGroup("Other", System.Windows.Forms.HorizontalAlignment.Left);
            this.panel1 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.Simulation = new System.Windows.Forms.TabPage();
            this.plotView = new OxyPlot.WindowsForms.PlotView();
            this.InsulinEffect = new System.Windows.Forms.TabPage();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.Results = new System.Windows.Forms.GroupBox();
            this.Indicators = new System.Windows.Forms.ListView();
            this.Header1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Header2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.ClearButton = new System.Windows.Forms.Button();
            this.CalculateButton = new System.Windows.Forms.Button();
            this.resetButton = new System.Windows.Forms.Button();
            this.UpdateInterval = new System.Windows.Forms.TrackBar();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button5 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.OutlierBGButton = new System.Windows.Forms.Button();
            this.MuteBGButton = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.I_BasalNeed = new System.Windows.Forms.MaskedTextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.C_CIF = new System.Windows.Forms.MaskedTextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.IP_ISF = new System.Windows.Forms.MaskedTextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.C_Halftime = new System.Windows.Forms.MaskedTextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.C_Peak = new System.Windows.Forms.MaskedTextBox();
            this.labelx = new System.Windows.Forms.Label();
            this.IP_Halftime = new System.Windows.Forms.MaskedTextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.IP_Peak = new System.Windows.Forms.MaskedTextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.GlyIndexInput = new System.Windows.Forms.MaskedTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.CarbsText = new System.Windows.Forms.MaskedTextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.BolusText = new System.Windows.Forms.MaskedTextBox();
            this.BumpISFButton = new System.Windows.Forms.Button();
            this.BGBumpButton = new System.Windows.Forms.Button();
            this.ModelStimuli = new System.Windows.Forms.RadioButton();
            this.SinusStimuli = new System.Windows.Forms.RadioButton();
            this.FlatLineStimuli = new System.Windows.Forms.RadioButton();
            this.ZigZagStimuli = new System.Windows.Forms.RadioButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.optimizerButton = new System.Windows.Forms.Button();
            this.ModulationLabel = new System.Windows.Forms.Label();
            this.modulationText = new System.Windows.Forms.MaskedTextBox();
            this.testModelButton = new System.Windows.Forms.CheckBox();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.button6 = new System.Windows.Forms.Button();
            this.label22 = new System.Windows.Forms.Label();
            this.freeFloatModelButton = new System.Windows.Forms.CheckBox();
            this.smartBasalHoldButton = new System.Windows.Forms.CheckBox();
            this.securityModelButton = new System.Windows.Forms.CheckBox();
            this.loadModelButton = new System.Windows.Forms.CheckBox();
            this.label21 = new System.Windows.Forms.Label();
            this.L_CIF = new System.Windows.Forms.MaskedTextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.L_ISF = new System.Windows.Forms.MaskedTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.P_TARGET = new System.Windows.Forms.MaskedTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.CarbsAbsorptionHalftimeInput = new System.Windows.Forms.MaskedTextBox();
            this.CarbsAbsorptionPeakInput = new System.Windows.Forms.MaskedTextBox();
            this.CarbsAbsorptionPerHourInput = new System.Windows.Forms.MaskedTextBox();
            this.PeakTime = new System.Windows.Forms.MaskedTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.Halflife = new System.Windows.Forms.MaskedTextBox();
            this.OptionPanel = new System.Windows.Forms.Panel();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.label27 = new System.Windows.Forms.Label();
            this.lastDecisionBox = new System.Windows.Forms.RichTextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.decisionsBox = new System.Windows.Forms.RichTextBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.driftCheckbox = new System.Windows.Forms.CheckBox();
            this.glycoPredictionCB = new System.Windows.Forms.CheckBox();
            this.SynthZeroPredictionCB = new System.Windows.Forms.CheckBox();
            this.SynthPredictionCB = new System.Windows.Forms.CheckBox();
            this.TrendPredictionCB = new System.Windows.Forms.CheckBox();
            this.zeroBasalPredictionCB = new System.Windows.Forms.CheckBox();
            this.basalPredictionCB = new System.Windows.Forms.CheckBox();
            this.carbPredictionCB = new System.Windows.Forms.CheckBox();
            this.insulinPredictionCB = new System.Windows.Forms.CheckBox();
            this.groupbox2 = new System.Windows.Forms.GroupBox();
            this.label25 = new System.Windows.Forms.Label();
            this.I_PumpEbolus = new System.Windows.Forms.MaskedTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.I_PumpBasal = new System.Windows.Forms.MaskedTextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.carbBolusIndicator = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.userBolusIndicator = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.correctionBolusIndicator = new System.Windows.Forms.Label();
            this.basalIndicator = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.BasalLabel = new System.Windows.Forms.Label();
            this.LogBox = new System.Windows.Forms.RichTextBox();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.timeoutButton = new System.Windows.Forms.Button();
            this.refreshButton = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.iterateOnceButton = new System.Windows.Forms.Button();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.Status = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.button8 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.Simulation.SuspendLayout();
            this.Results.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.UpdateInterval)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.OptionPanel.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupbox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.Status.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.tabControl1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(50);
            this.panel1.Size = new System.Drawing.Size(3075, 1022);
            this.panel1.TabIndex = 16;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.Simulation);
            this.tabControl1.Controls.Add(this.InsulinEffect);
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(50, 50);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(2975, 922);
            this.tabControl1.TabIndex = 11;
            // 
            // Simulation
            // 
            this.Simulation.Controls.Add(this.plotView);
            this.Simulation.Location = new System.Drawing.Point(4, 47);
            this.Simulation.Name = "Simulation";
            this.Simulation.Padding = new System.Windows.Forms.Padding(3);
            this.Simulation.Size = new System.Drawing.Size(2967, 871);
            this.Simulation.TabIndex = 0;
            this.Simulation.Text = "Simulator";
            this.Simulation.UseVisualStyleBackColor = true;
            // 
            // plotView
            // 
            this.plotView.BackColor = System.Drawing.Color.Black;
            this.plotView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.plotView.Location = new System.Drawing.Point(3, 3);
            this.plotView.Name = "plotView";
            this.plotView.PanCursor = System.Windows.Forms.Cursors.Hand;
            this.plotView.Size = new System.Drawing.Size(2961, 865);
            this.plotView.TabIndex = 0;
            this.plotView.Text = "plotView";
            this.plotView.ZoomHorizontalCursor = System.Windows.Forms.Cursors.SizeWE;
            this.plotView.ZoomRectangleCursor = System.Windows.Forms.Cursors.SizeNWSE;
            this.plotView.ZoomVerticalCursor = System.Windows.Forms.Cursors.SizeNS;
            // 
            // InsulinEffect
            // 
            this.InsulinEffect.Location = new System.Drawing.Point(4, 47);
            this.InsulinEffect.Name = "InsulinEffect";
            this.InsulinEffect.Size = new System.Drawing.Size(2967, 871);
            this.InsulinEffect.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Location = new System.Drawing.Point(4, 47);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Size = new System.Drawing.Size(2967, 871);
            this.tabPage1.TabIndex = 2;
            // 
            // Results
            // 
            this.Results.Controls.Add(this.Indicators);
            this.Results.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Results.Location = new System.Drawing.Point(0, 0);
            this.Results.Margin = new System.Windows.Forms.Padding(50);
            this.Results.MinimumSize = new System.Drawing.Size(300, 0);
            this.Results.Name = "Results";
            this.Results.Padding = new System.Windows.Forms.Padding(50);
            this.Results.Size = new System.Drawing.Size(581, 1719);
            this.Results.TabIndex = 18;
            this.Results.TabStop = false;
            this.Results.Text = "Model Results";
            this.Results.Enter += new System.EventHandler(this.Results_Enter);
            // 
            // Indicators
            // 
            this.Indicators.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Header1,
            this.Header2});
            this.Indicators.Dock = System.Windows.Forms.DockStyle.Fill;
            this.Indicators.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.857143F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Indicators.GridLines = true;
            listViewGroup1.Header = "General";
            listViewGroup1.Name = "GeneralGroup";
            listViewGroup2.Header = "Loop";
            listViewGroup2.Name = "LoopGroup";
            listViewGroup3.Header = "Bolus";
            listViewGroup3.Name = "BolusGroup";
            listViewGroup4.Header = "Carbs";
            listViewGroup4.Name = "CarbsGroup";
            listViewGroup5.Header = "Basal";
            listViewGroup5.Name = "BasalGroup";
            listViewGroup6.Header = "Glycogen";
            listViewGroup6.Name = "GlycogenGroup";
            listViewGroup7.Header = "Statistics";
            listViewGroup7.Name = "Statistics";
            listViewGroup8.Header = "Other";
            listViewGroup8.Name = "OtherGroup";
            this.Indicators.Groups.AddRange(new System.Windows.Forms.ListViewGroup[] {
            listViewGroup1,
            listViewGroup2,
            listViewGroup3,
            listViewGroup4,
            listViewGroup5,
            listViewGroup6,
            listViewGroup7,
            listViewGroup8});
            this.Indicators.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.Indicators.HideSelection = false;
            this.Indicators.HoverSelection = true;
            this.Indicators.Location = new System.Drawing.Point(50, 72);
            this.Indicators.Name = "Indicators";
            this.Indicators.Size = new System.Drawing.Size(481, 1597);
            this.Indicators.TabIndex = 0;
            this.Indicators.UseCompatibleStateImageBehavior = false;
            this.Indicators.View = System.Windows.Forms.View.Details;
            // 
            // Header1
            // 
            this.Header1.Text = "Indicator";
            this.Header1.Width = 180;
            // 
            // Header2
            // 
            this.Header2.Text = "Value";
            this.Header2.Width = 240;
            // 
            // ClearButton
            // 
            this.ClearButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.ClearButton.Location = new System.Drawing.Point(50, 131);
            this.ClearButton.Margin = new System.Windows.Forms.Padding(4);
            this.ClearButton.Name = "ClearButton";
            this.ClearButton.Size = new System.Drawing.Size(129, 59);
            this.ClearButton.TabIndex = 6;
            this.ClearButton.Text = "Clear";
            this.ClearButton.UseVisualStyleBackColor = true;
            this.ClearButton.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // CalculateButton
            // 
            this.CalculateButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.CalculateButton.Location = new System.Drawing.Point(50, 51);
            this.CalculateButton.Margin = new System.Windows.Forms.Padding(15);
            this.CalculateButton.Name = "CalculateButton";
            this.CalculateButton.Size = new System.Drawing.Size(129, 61);
            this.CalculateButton.TabIndex = 0;
            this.CalculateButton.Text = "Calculate";
            this.CalculateButton.UseVisualStyleBackColor = true;
            this.CalculateButton.Click += new System.EventHandler(this.CalculateButton_Click);
            // 
            // resetButton
            // 
            this.resetButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.resetButton.Location = new System.Drawing.Point(215, 131);
            this.resetButton.Margin = new System.Windows.Forms.Padding(4);
            this.resetButton.Name = "resetButton";
            this.resetButton.Size = new System.Drawing.Size(142, 59);
            this.resetButton.TabIndex = 9;
            this.resetButton.Text = "Reset";
            this.resetButton.UseVisualStyleBackColor = true;
            this.resetButton.Click += new System.EventHandler(this.button4_Click);
            // 
            // UpdateInterval
            // 
            this.UpdateInterval.Location = new System.Drawing.Point(50, 216);
            this.UpdateInterval.Maximum = 100;
            this.UpdateInterval.Minimum = 1;
            this.UpdateInterval.Name = "UpdateInterval";
            this.UpdateInterval.Size = new System.Drawing.Size(460, 80);
            this.UpdateInterval.TabIndex = 14;
            this.UpdateInterval.Value = 35;
            this.UpdateInterval.Scroll += new System.EventHandler(this.trackBar1_Scroll);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button8);
            this.groupBox1.Controls.Add(this.button5);
            this.groupBox1.Controls.Add(this.button4);
            this.groupBox1.Controls.Add(this.OutlierBGButton);
            this.groupBox1.Controls.Add(this.MuteBGButton);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.I_BasalNeed);
            this.groupBox1.Controls.Add(this.label18);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.C_CIF);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.IP_ISF);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.C_Halftime);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.C_Peak);
            this.groupBox1.Controls.Add(this.labelx);
            this.groupBox1.Controls.Add(this.IP_Halftime);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.IP_Peak);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.GlyIndexInput);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.CarbsText);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.BolusText);
            this.groupBox1.Controls.Add(this.BumpISFButton);
            this.groupBox1.Controls.Add(this.BGBumpButton);
            this.groupBox1.Location = new System.Drawing.Point(36, 4);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(1248, 528);
            this.groupBox1.TabIndex = 11;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Virtual Person";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(289, 454);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(169, 52);
            this.button5.TabIndex = 35;
            this.button5.Text = "Nudge BG Down";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(127, 454);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(151, 52);
            this.button4.TabIndex = 34;
            this.button4.Text = "Nudge BG Up";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click_1);
            // 
            // OutlierBGButton
            // 
            this.OutlierBGButton.Location = new System.Drawing.Point(1113, 454);
            this.OutlierBGButton.Name = "OutlierBGButton";
            this.OutlierBGButton.Size = new System.Drawing.Size(121, 52);
            this.OutlierBGButton.TabIndex = 33;
            this.OutlierBGButton.Text = "Outlier BG";
            this.OutlierBGButton.UseVisualStyleBackColor = true;
            this.OutlierBGButton.Click += new System.EventHandler(this.OutlierBGButton_Click);
            // 
            // MuteBGButton
            // 
            this.MuteBGButton.Location = new System.Drawing.Point(986, 454);
            this.MuteBGButton.Name = "MuteBGButton";
            this.MuteBGButton.Size = new System.Drawing.Size(121, 52);
            this.MuteBGButton.TabIndex = 32;
            this.MuteBGButton.Text = "Mute BG";
            this.MuteBGButton.UseVisualStyleBackColor = true;
            this.MuteBGButton.Click += new System.EventHandler(this.MuteBGButton_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(885, 454);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(95, 52);
            this.button2.TabIndex = 31;
            this.button2.Text = "Drop BG";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(68, 370);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(160, 32);
            this.label12.TabIndex = 30;
            this.label12.Text = "Glycogen/h";
            // 
            // I_BasalNeed
            // 
            this.I_BasalNeed.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.I_BasalNeed.Location = new System.Drawing.Point(251, 362);
            this.I_BasalNeed.Mask = "00";
            this.I_BasalNeed.Name = "I_BasalNeed";
            this.I_BasalNeed.Size = new System.Drawing.Size(100, 45);
            this.I_BasalNeed.TabIndex = 29;
            this.I_BasalNeed.Text = "32";
            this.I_BasalNeed.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.I_BasalNeed_MaskInputRejected);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(742, 45);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(78, 32);
            this.label18.TabIndex = 28;
            this.label18.Text = "Input";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(424, 293);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(59, 32);
            this.label17.TabIndex = 27;
            this.label17.Text = "CIF";
            // 
            // C_CIF
            // 
            this.C_CIF.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.C_CIF.Location = new System.Drawing.Point(558, 285);
            this.C_CIF.Mask = "00";
            this.C_CIF.Name = "C_CIF";
            this.C_CIF.Size = new System.Drawing.Size(100, 45);
            this.C_CIF.TabIndex = 26;
            this.C_CIF.Text = "10";
            this.C_CIF.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.C_CIF_MaskInputRejected);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(68, 288);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(58, 32);
            this.label16.TabIndex = 25;
            this.label16.Text = "ISF";
            // 
            // IP_ISF
            // 
            this.IP_ISF.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IP_ISF.Location = new System.Drawing.Point(251, 280);
            this.IP_ISF.Mask = "000";
            this.IP_ISF.Name = "IP_ISF";
            this.IP_ISF.Size = new System.Drawing.Size(100, 45);
            this.IP_ISF.TabIndex = 24;
            this.IP_ISF.Text = "130";
            this.IP_ISF.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.IP_ISF_MaskInputRejected);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(424, 203);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(120, 32);
            this.label13.TabIndex = 23;
            this.label13.Text = "Halftime";
            // 
            // C_Halftime
            // 
            this.C_Halftime.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.C_Halftime.Location = new System.Drawing.Point(558, 195);
            this.C_Halftime.Mask = "00";
            this.C_Halftime.Name = "C_Halftime";
            this.C_Halftime.Size = new System.Drawing.Size(100, 45);
            this.C_Halftime.TabIndex = 22;
            this.C_Halftime.Text = "25";
            this.C_Halftime.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.C_Halftime_MaskInputRejected);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(424, 120);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(80, 32);
            this.label14.TabIndex = 21;
            this.label14.Text = "Peak";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(394, 45);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(229, 32);
            this.label15.TabIndex = 20;
            this.label15.Text = "Carb Parameters";
            // 
            // C_Peak
            // 
            this.C_Peak.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.C_Peak.Location = new System.Drawing.Point(558, 112);
            this.C_Peak.Mask = "00";
            this.C_Peak.Name = "C_Peak";
            this.C_Peak.Size = new System.Drawing.Size(100, 45);
            this.C_Peak.TabIndex = 19;
            this.C_Peak.Text = "35";
            this.C_Peak.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.C_Peak_MaskInputRejected);
            // 
            // labelx
            // 
            this.labelx.AutoSize = true;
            this.labelx.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelx.Location = new System.Drawing.Point(68, 203);
            this.labelx.Name = "labelx";
            this.labelx.Size = new System.Drawing.Size(120, 32);
            this.labelx.TabIndex = 18;
            this.labelx.Text = "Halftime";
            // 
            // IP_Halftime
            // 
            this.IP_Halftime.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IP_Halftime.Location = new System.Drawing.Point(251, 195);
            this.IP_Halftime.Mask = "00";
            this.IP_Halftime.Name = "IP_Halftime";
            this.IP_Halftime.Size = new System.Drawing.Size(100, 45);
            this.IP_Halftime.TabIndex = 17;
            this.IP_Halftime.Text = "35";
            this.IP_Halftime.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.IP_Halftime_MaskInputRejected);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(68, 120);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(80, 32);
            this.label11.TabIndex = 16;
            this.label11.Text = "Peak";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(27, 45);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(251, 32);
            this.label10.TabIndex = 15;
            this.label10.Text = "Insulin Parameters";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // IP_Peak
            // 
            this.IP_Peak.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IP_Peak.Location = new System.Drawing.Point(251, 112);
            this.IP_Peak.Mask = "00";
            this.IP_Peak.Name = "IP_Peak";
            this.IP_Peak.Size = new System.Drawing.Size(100, 45);
            this.IP_Peak.TabIndex = 14;
            this.IP_Peak.Text = "50";
            this.IP_Peak.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.IP_Peak_MaskInputRejected);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(471, 454);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(104, 52);
            this.button1.TabIndex = 13;
            this.button1.Text = "Slow dive";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(754, 293);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(127, 32);
            this.label9.TabIndex = 11;
            this.label9.Text = "GlyIndex";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // GlyIndexInput
            // 
            this.GlyIndexInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GlyIndexInput.Location = new System.Drawing.Point(912, 285);
            this.GlyIndexInput.Mask = "00";
            this.GlyIndexInput.Name = "GlyIndexInput";
            this.GlyIndexInput.Size = new System.Drawing.Size(100, 45);
            this.GlyIndexInput.TabIndex = 10;
            this.GlyIndexInput.Text = "55";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(754, 208);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(90, 32);
            this.label8.TabIndex = 9;
            this.label8.Text = "Carbs";
            // 
            // CarbsText
            // 
            this.CarbsText.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CarbsText.Location = new System.Drawing.Point(912, 205);
            this.CarbsText.Mask = "00";
            this.CarbsText.Name = "CarbsText";
            this.CarbsText.Size = new System.Drawing.Size(100, 45);
            this.CarbsText.TabIndex = 8;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(754, 120);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(87, 32);
            this.label7.TabIndex = 7;
            this.label7.Text = "Bolus";
            // 
            // BolusText
            // 
            this.BolusText.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BolusText.Location = new System.Drawing.Point(912, 117);
            this.BolusText.Mask = "0.0";
            this.BolusText.Name = "BolusText";
            this.BolusText.Size = new System.Drawing.Size(100, 45);
            this.BolusText.TabIndex = 2;
            this.BolusText.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.BolusText_MaskInputRejected);
            // 
            // BumpISFButton
            // 
            this.BumpISFButton.Location = new System.Drawing.Point(589, 454);
            this.BumpISFButton.Name = "BumpISFButton";
            this.BumpISFButton.Size = new System.Drawing.Size(107, 52);
            this.BumpISFButton.TabIndex = 6;
            this.BumpISFButton.Text = "Bump ISF";
            this.BumpISFButton.UseVisualStyleBackColor = true;
            // 
            // BGBumpButton
            // 
            this.BGBumpButton.Location = new System.Drawing.Point(10, 454);
            this.BGBumpButton.Name = "BGBumpButton";
            this.BGBumpButton.Size = new System.Drawing.Size(108, 52);
            this.BGBumpButton.TabIndex = 3;
            this.BGBumpButton.Text = "Bump BG";
            this.BGBumpButton.UseVisualStyleBackColor = true;
            this.BGBumpButton.Click += new System.EventHandler(this.BGBumpButton_Click);
            // 
            // ModelStimuli
            // 
            this.ModelStimuli.AutoSize = true;
            this.ModelStimuli.Checked = true;
            this.ModelStimuli.Location = new System.Drawing.Point(38, 70);
            this.ModelStimuli.Margin = new System.Windows.Forms.Padding(4);
            this.ModelStimuli.Name = "ModelStimuli";
            this.ModelStimuli.Size = new System.Drawing.Size(135, 29);
            this.ModelStimuli.TabIndex = 12;
            this.ModelStimuli.TabStop = true;
            this.ModelStimuli.Tag = "4";
            this.ModelStimuli.Text = "Aggressive";
            this.ModelStimuli.UseVisualStyleBackColor = true;
            this.ModelStimuli.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged_1);
            // 
            // SinusStimuli
            // 
            this.SinusStimuli.AutoSize = true;
            this.SinusStimuli.Location = new System.Drawing.Point(38, 128);
            this.SinusStimuli.Margin = new System.Windows.Forms.Padding(4);
            this.SinusStimuli.Name = "SinusStimuli";
            this.SinusStimuli.Size = new System.Drawing.Size(120, 29);
            this.SinusStimuli.TabIndex = 2;
            this.SinusStimuli.Tag = "3";
            this.SinusStimuli.Text = "Moderate";
            this.SinusStimuli.UseVisualStyleBackColor = true;
            this.SinusStimuli.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // FlatLineStimuli
            // 
            this.FlatLineStimuli.AutoSize = true;
            this.FlatLineStimuli.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.FlatLineStimuli.Location = new System.Drawing.Point(38, 188);
            this.FlatLineStimuli.Margin = new System.Windows.Forms.Padding(4);
            this.FlatLineStimuli.Name = "FlatLineStimuli";
            this.FlatLineStimuli.Size = new System.Drawing.Size(153, 29);
            this.FlatLineStimuli.TabIndex = 3;
            this.FlatLineStimuli.Tag = "2";
            this.FlatLineStimuli.Text = "Low suspend";
            this.FlatLineStimuli.UseVisualStyleBackColor = true;
            this.FlatLineStimuli.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // ZigZagStimuli
            // 
            this.ZigZagStimuli.AutoSize = true;
            this.ZigZagStimuli.Location = new System.Drawing.Point(39, 246);
            this.ZigZagStimuli.Margin = new System.Windows.Forms.Padding(4);
            this.ZigZagStimuli.Name = "ZigZagStimuli";
            this.ZigZagStimuli.Size = new System.Drawing.Size(139, 29);
            this.ZigZagStimuli.TabIndex = 5;
            this.ZigZagStimuli.Tag = "1";
            this.ZigZagStimuli.Text = "Stop Insulin";
            this.ZigZagStimuli.UseVisualStyleBackColor = true;
            this.ZigZagStimuli.CheckedChanged += new System.EventHandler(this.ZigZagStimuli_CheckedChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.optimizerButton);
            this.groupBox3.Controls.Add(this.ModulationLabel);
            this.groupBox3.Controls.Add(this.modulationText);
            this.groupBox3.Controls.Add(this.testModelButton);
            this.groupBox3.Controls.Add(this.radioButton1);
            this.groupBox3.Controls.Add(this.button6);
            this.groupBox3.Controls.Add(this.label22);
            this.groupBox3.Controls.Add(this.freeFloatModelButton);
            this.groupBox3.Controls.Add(this.smartBasalHoldButton);
            this.groupBox3.Controls.Add(this.securityModelButton);
            this.groupBox3.Controls.Add(this.loadModelButton);
            this.groupBox3.Controls.Add(this.label21);
            this.groupBox3.Controls.Add(this.L_CIF);
            this.groupBox3.Controls.Add(this.label20);
            this.groupBox3.Controls.Add(this.L_ISF);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.label19);
            this.groupBox3.Controls.Add(this.label3);
            this.groupBox3.Controls.Add(this.P_TARGET);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.CarbsAbsorptionHalftimeInput);
            this.groupBox3.Controls.Add(this.CarbsAbsorptionPeakInput);
            this.groupBox3.Controls.Add(this.CarbsAbsorptionPerHourInput);
            this.groupBox3.Controls.Add(this.PeakTime);
            this.groupBox3.Controls.Add(this.label2);
            this.groupBox3.Controls.Add(this.Halflife);
            this.groupBox3.Controls.Add(this.ModelStimuli);
            this.groupBox3.Controls.Add(this.ZigZagStimuli);
            this.groupBox3.Controls.Add(this.FlatLineStimuli);
            this.groupBox3.Controls.Add(this.SinusStimuli);
            this.groupBox3.Location = new System.Drawing.Point(1316, 17);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(1281, 515);
            this.groupBox3.TabIndex = 17;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Loop Settings";
            this.groupBox3.Enter += new System.EventHandler(this.groupBox3_Enter);
            // 
            // optimizerButton
            // 
            this.optimizerButton.Location = new System.Drawing.Point(164, 441);
            this.optimizerButton.Name = "optimizerButton";
            this.optimizerButton.Size = new System.Drawing.Size(209, 52);
            this.optimizerButton.TabIndex = 42;
            this.optimizerButton.Text = "Run Optimizer";
            this.optimizerButton.UseVisualStyleBackColor = true;
            this.optimizerButton.Click += new System.EventHandler(this.optimizerButton_Click);
            // 
            // ModulationLabel
            // 
            this.ModulationLabel.AutoSize = true;
            this.ModulationLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ModulationLabel.Location = new System.Drawing.Point(183, 315);
            this.ModulationLabel.Name = "ModulationLabel";
            this.ModulationLabel.Size = new System.Drawing.Size(156, 32);
            this.ModulationLabel.TabIndex = 41;
            this.ModulationLabel.Text = "Modulation";
            // 
            // modulationText
            // 
            this.modulationText.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.modulationText.Location = new System.Drawing.Point(364, 309);
            this.modulationText.Mask = "000%";
            this.modulationText.Name = "modulationText";
            this.modulationText.Size = new System.Drawing.Size(100, 45);
            this.modulationText.TabIndex = 40;
            this.modulationText.Text = "100";
            // 
            // testModelButton
            // 
            this.testModelButton.AutoSize = true;
            this.testModelButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.testModelButton.Location = new System.Drawing.Point(1014, 375);
            this.testModelButton.Name = "testModelButton";
            this.testModelButton.Size = new System.Drawing.Size(181, 36);
            this.testModelButton.TabIndex = 39;
            this.testModelButton.Text = "Test Model";
            this.testModelButton.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(39, 305);
            this.radioButton1.Margin = new System.Windows.Forms.Padding(4);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(93, 29);
            this.radioButton1.TabIndex = 38;
            this.radioButton1.Tag = "0";
            this.radioButton1.Text = "Offline";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged_2);
            // 
            // button6
            // 
            this.button6.Location = new System.Drawing.Point(23, 441);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(121, 52);
            this.button6.TabIndex = 36;
            this.button6.Text = "Insulin Fit";
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(1008, 47);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(224, 32);
            this.label22.TabIndex = 37;
            this.label22.Text = "Decision Models";
            // 
            // freeFloatModelButton
            // 
            this.freeFloatModelButton.AutoSize = true;
            this.freeFloatModelButton.Checked = true;
            this.freeFloatModelButton.CheckState = System.Windows.Forms.CheckState.Checked;
            this.freeFloatModelButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.freeFloatModelButton.Location = new System.Drawing.Point(1014, 112);
            this.freeFloatModelButton.Name = "freeFloatModelButton";
            this.freeFloatModelButton.Size = new System.Drawing.Size(248, 36);
            this.freeFloatModelButton.TabIndex = 18;
            this.freeFloatModelButton.Text = "FreeFloat Model";
            this.freeFloatModelButton.UseVisualStyleBackColor = true;
            this.freeFloatModelButton.CheckedChanged += new System.EventHandler(this.freeFloatModelButton_CheckedChanged);
            // 
            // smartBasalHoldButton
            // 
            this.smartBasalHoldButton.AutoSize = true;
            this.smartBasalHoldButton.Checked = true;
            this.smartBasalHoldButton.CheckState = System.Windows.Forms.CheckState.Checked;
            this.smartBasalHoldButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.smartBasalHoldButton.Location = new System.Drawing.Point(1014, 183);
            this.smartBasalHoldButton.Name = "smartBasalHoldButton";
            this.smartBasalHoldButton.Size = new System.Drawing.Size(261, 36);
            this.smartBasalHoldButton.TabIndex = 20;
            this.smartBasalHoldButton.Text = "Smart Basal Hold";
            this.smartBasalHoldButton.UseVisualStyleBackColor = true;
            this.smartBasalHoldButton.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // securityModelButton
            // 
            this.securityModelButton.AutoSize = true;
            this.securityModelButton.Checked = true;
            this.securityModelButton.CheckState = System.Windows.Forms.CheckState.Checked;
            this.securityModelButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.securityModelButton.Location = new System.Drawing.Point(1014, 315);
            this.securityModelButton.Name = "securityModelButton";
            this.securityModelButton.Size = new System.Drawing.Size(229, 36);
            this.securityModelButton.TabIndex = 21;
            this.securityModelButton.Text = "Security Model";
            this.securityModelButton.UseVisualStyleBackColor = true;
            this.securityModelButton.CheckedChanged += new System.EventHandler(this.securityModelButton_CheckedChanged);
            // 
            // loadModelButton
            // 
            this.loadModelButton.AutoSize = true;
            this.loadModelButton.Checked = true;
            this.loadModelButton.CheckState = System.Windows.Forms.CheckState.Checked;
            this.loadModelButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loadModelButton.Location = new System.Drawing.Point(1014, 252);
            this.loadModelButton.Name = "loadModelButton";
            this.loadModelButton.Size = new System.Drawing.Size(190, 36);
            this.loadModelButton.TabIndex = 19;
            this.loadModelButton.Text = "Load Model";
            this.loadModelButton.UseVisualStyleBackColor = true;
            this.loadModelButton.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(274, 235);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(59, 32);
            this.label21.TabIndex = 36;
            this.label21.Text = "CIF";
            // 
            // L_CIF
            // 
            this.L_CIF.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.L_CIF.Location = new System.Drawing.Point(364, 229);
            this.L_CIF.Mask = "00.0";
            this.L_CIF.Name = "L_CIF";
            this.L_CIF.Size = new System.Drawing.Size(100, 45);
            this.L_CIF.TabIndex = 35;
            this.L_CIF.Text = "10";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(274, 155);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(58, 32);
            this.label20.TabIndex = 34;
            this.label20.Text = "ISF";
            // 
            // L_ISF
            // 
            this.L_ISF.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.L_ISF.Location = new System.Drawing.Point(364, 142);
            this.L_ISF.Mask = "000";
            this.L_ISF.Name = "L_ISF";
            this.L_ISF.Size = new System.Drawing.Size(100, 45);
            this.L_ISF.TabIndex = 33;
            this.L_ISF.Text = "130";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(542, 33);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(170, 32);
            this.label6.TabIndex = 9;
            this.label6.Text = "Insulin Peak";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(542, 341);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(258, 32);
            this.label4.TabIndex = 7;
            this.label4.Text = "Carb Absorption / h";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(238, 67);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(97, 32);
            this.label19.TabIndex = 32;
            this.label19.Text = "Target";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(542, 190);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(209, 32);
            this.label3.TabIndex = 6;
            this.label3.Text = "Carb Peak time";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // P_TARGET
            // 
            this.P_TARGET.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.P_TARGET.Location = new System.Drawing.Point(364, 59);
            this.P_TARGET.Mask = "000";
            this.P_TARGET.Name = "P_TARGET";
            this.P_TARGET.Size = new System.Drawing.Size(100, 45);
            this.P_TARGET.TabIndex = 31;
            this.P_TARGET.Text = "115";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(542, 111);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(210, 32);
            this.label5.TabIndex = 8;
            this.label5.Text = "Insulin Halftime";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // CarbsAbsorptionHalftimeInput
            // 
            this.CarbsAbsorptionHalftimeInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CarbsAbsorptionHalftimeInput.Location = new System.Drawing.Point(827, 258);
            this.CarbsAbsorptionHalftimeInput.Mask = "00";
            this.CarbsAbsorptionHalftimeInput.Name = "CarbsAbsorptionHalftimeInput";
            this.CarbsAbsorptionHalftimeInput.Size = new System.Drawing.Size(100, 45);
            this.CarbsAbsorptionHalftimeInput.TabIndex = 2;
            this.CarbsAbsorptionHalftimeInput.Text = "45";
            this.CarbsAbsorptionHalftimeInput.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.CarbsAbsorptionHalftimeInput_MaskInputRejected);
            // 
            // CarbsAbsorptionPeakInput
            // 
            this.CarbsAbsorptionPeakInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CarbsAbsorptionPeakInput.Location = new System.Drawing.Point(827, 182);
            this.CarbsAbsorptionPeakInput.Mask = "00";
            this.CarbsAbsorptionPeakInput.Name = "CarbsAbsorptionPeakInput";
            this.CarbsAbsorptionPeakInput.Size = new System.Drawing.Size(100, 45);
            this.CarbsAbsorptionPeakInput.TabIndex = 3;
            this.CarbsAbsorptionPeakInput.Text = "25";
            // 
            // CarbsAbsorptionPerHourInput
            // 
            this.CarbsAbsorptionPerHourInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CarbsAbsorptionPerHourInput.Location = new System.Drawing.Point(827, 333);
            this.CarbsAbsorptionPerHourInput.Mask = "00";
            this.CarbsAbsorptionPerHourInput.Name = "CarbsAbsorptionPerHourInput";
            this.CarbsAbsorptionPerHourInput.Size = new System.Drawing.Size(100, 45);
            this.CarbsAbsorptionPerHourInput.TabIndex = 4;
            this.CarbsAbsorptionPerHourInput.Text = "25";
            // 
            // PeakTime
            // 
            this.PeakTime.CutCopyMaskFormat = System.Windows.Forms.MaskFormat.ExcludePromptAndLiterals;
            this.PeakTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PeakTime.Location = new System.Drawing.Point(827, 28);
            this.PeakTime.Mask = "00";
            this.PeakTime.Name = "PeakTime";
            this.PeakTime.Size = new System.Drawing.Size(100, 45);
            this.PeakTime.TabIndex = 1;
            this.PeakTime.Text = "60";
            this.PeakTime.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.maskedTextBox2_MaskInputRejected);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(542, 266);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(188, 32);
            this.label2.TabIndex = 5;
            this.label2.Text = "Carb Halftime";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // Halflife
            // 
            this.Halflife.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Halflife.Location = new System.Drawing.Point(827, 103);
            this.Halflife.Mask = "00";
            this.Halflife.Name = "Halflife";
            this.Halflife.Size = new System.Drawing.Size(100, 45);
            this.Halflife.TabIndex = 0;
            this.Halflife.Text = "45";
            // 
            // OptionPanel
            // 
            this.OptionPanel.Controls.Add(this.groupBox5);
            this.OptionPanel.Controls.Add(this.groupBox4);
            this.OptionPanel.Controls.Add(this.groupbox2);
            this.OptionPanel.Controls.Add(this.LogBox);
            this.OptionPanel.Controls.Add(this.groupBox3);
            this.OptionPanel.Controls.Add(this.groupBox1);
            this.OptionPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.OptionPanel.Location = new System.Drawing.Point(0, 0);
            this.OptionPanel.Name = "OptionPanel";
            this.OptionPanel.Size = new System.Drawing.Size(3075, 1050);
            this.OptionPanel.TabIndex = 17;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.label27);
            this.groupBox5.Controls.Add(this.lastDecisionBox);
            this.groupBox5.Controls.Add(this.label24);
            this.groupBox5.Controls.Add(this.decisionsBox);
            this.groupBox5.Location = new System.Drawing.Point(1591, 562);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(1074, 451);
            this.groupBox5.TabIndex = 41;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Loop Decision";
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(38, 205);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(168, 25);
            this.label27.TabIndex = 3;
            this.label27.Text = "Iteration decisions";
            // 
            // lastDecisionBox
            // 
            this.lastDecisionBox.Location = new System.Drawing.Point(29, 81);
            this.lastDecisionBox.Name = "lastDecisionBox";
            this.lastDecisionBox.Size = new System.Drawing.Size(1015, 85);
            this.lastDecisionBox.TabIndex = 2;
            this.lastDecisionBox.Text = "";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(38, 47);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(211, 25);
            this.label24.TabIndex = 1;
            this.label24.Text = "Last executed decision";
            this.label24.Click += new System.EventHandler(this.label24_Click);
            // 
            // decisionsBox
            // 
            this.decisionsBox.HideSelection = false;
            this.decisionsBox.Location = new System.Drawing.Point(26, 244);
            this.decisionsBox.Name = "decisionsBox";
            this.decisionsBox.Size = new System.Drawing.Size(1018, 142);
            this.decisionsBox.TabIndex = 0;
            this.decisionsBox.Text = "";
            this.decisionsBox.WordWrap = false;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.driftCheckbox);
            this.groupBox4.Controls.Add(this.glycoPredictionCB);
            this.groupBox4.Controls.Add(this.SynthZeroPredictionCB);
            this.groupBox4.Controls.Add(this.SynthPredictionCB);
            this.groupBox4.Controls.Add(this.TrendPredictionCB);
            this.groupBox4.Controls.Add(this.zeroBasalPredictionCB);
            this.groupBox4.Controls.Add(this.basalPredictionCB);
            this.groupBox4.Controls.Add(this.carbPredictionCB);
            this.groupBox4.Controls.Add(this.insulinPredictionCB);
            this.groupBox4.Location = new System.Drawing.Point(2640, 30);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(381, 502);
            this.groupBox4.TabIndex = 40;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Graph";
            // 
            // driftCheckbox
            // 
            this.driftCheckbox.AutoSize = true;
            this.driftCheckbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.857143F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.driftCheckbox.Location = new System.Drawing.Point(64, 447);
            this.driftCheckbox.Name = "driftCheckbox";
            this.driftCheckbox.Size = new System.Drawing.Size(82, 33);
            this.driftCheckbox.TabIndex = 8;
            this.driftCheckbox.Text = "Drift";
            this.driftCheckbox.UseVisualStyleBackColor = true;
            // 
            // glycoPredictionCB
            // 
            this.glycoPredictionCB.AutoSize = true;
            this.glycoPredictionCB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.857143F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.glycoPredictionCB.Location = new System.Drawing.Point(64, 147);
            this.glycoPredictionCB.Name = "glycoPredictionCB";
            this.glycoPredictionCB.Size = new System.Drawing.Size(215, 33);
            this.glycoPredictionCB.TabIndex = 7;
            this.glycoPredictionCB.Text = "Glyco Prediction";
            this.glycoPredictionCB.UseVisualStyleBackColor = true;
            // 
            // SynthZeroPredictionCB
            // 
            this.SynthZeroPredictionCB.AutoSize = true;
            this.SynthZeroPredictionCB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.857143F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SynthZeroPredictionCB.Location = new System.Drawing.Point(64, 389);
            this.SynthZeroPredictionCB.Name = "SynthZeroPredictionCB";
            this.SynthZeroPredictionCB.Size = new System.Drawing.Size(262, 33);
            this.SynthZeroPredictionCB.TabIndex = 6;
            this.SynthZeroPredictionCB.Text = "Synthetic Zero  Pred.";
            this.SynthZeroPredictionCB.UseVisualStyleBackColor = true;
            this.SynthZeroPredictionCB.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged_1);
            // 
            // SynthPredictionCB
            // 
            this.SynthPredictionCB.AutoSize = true;
            this.SynthPredictionCB.Checked = true;
            this.SynthPredictionCB.CheckState = System.Windows.Forms.CheckState.Checked;
            this.SynthPredictionCB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.857143F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SynthPredictionCB.Location = new System.Drawing.Point(64, 337);
            this.SynthPredictionCB.Name = "SynthPredictionCB";
            this.SynthPredictionCB.Size = new System.Drawing.Size(251, 33);
            this.SynthPredictionCB.TabIndex = 5;
            this.SynthPredictionCB.Text = "Synthetic Prediction";
            this.SynthPredictionCB.UseVisualStyleBackColor = true;
            this.SynthPredictionCB.CheckedChanged += new System.EventHandler(this.SynthPredictionCB_CheckedChanged);
            // 
            // TrendPredictionCB
            // 
            this.TrendPredictionCB.AutoSize = true;
            this.TrendPredictionCB.Checked = true;
            this.TrendPredictionCB.CheckState = System.Windows.Forms.CheckState.Checked;
            this.TrendPredictionCB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.857143F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TrendPredictionCB.Location = new System.Drawing.Point(64, 289);
            this.TrendPredictionCB.Name = "TrendPredictionCB";
            this.TrendPredictionCB.Size = new System.Drawing.Size(219, 33);
            this.TrendPredictionCB.TabIndex = 4;
            this.TrendPredictionCB.Text = "Trend Prediction";
            this.TrendPredictionCB.UseVisualStyleBackColor = true;
            // 
            // zeroBasalPredictionCB
            // 
            this.zeroBasalPredictionCB.AutoSize = true;
            this.zeroBasalPredictionCB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.857143F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.zeroBasalPredictionCB.Location = new System.Drawing.Point(64, 242);
            this.zeroBasalPredictionCB.Name = "zeroBasalPredictionCB";
            this.zeroBasalPredictionCB.Size = new System.Drawing.Size(270, 33);
            this.zeroBasalPredictionCB.TabIndex = 3;
            this.zeroBasalPredictionCB.Text = "Zero Basal Prediction";
            this.zeroBasalPredictionCB.UseVisualStyleBackColor = true;
            // 
            // basalPredictionCB
            // 
            this.basalPredictionCB.AutoSize = true;
            this.basalPredictionCB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.857143F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.basalPredictionCB.Location = new System.Drawing.Point(64, 196);
            this.basalPredictionCB.Name = "basalPredictionCB";
            this.basalPredictionCB.Size = new System.Drawing.Size(214, 33);
            this.basalPredictionCB.TabIndex = 2;
            this.basalPredictionCB.Text = "Basal Prediction";
            this.basalPredictionCB.UseVisualStyleBackColor = true;
            // 
            // carbPredictionCB
            // 
            this.carbPredictionCB.AutoSize = true;
            this.carbPredictionCB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.857143F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.carbPredictionCB.Location = new System.Drawing.Point(64, 102);
            this.carbPredictionCB.Name = "carbPredictionCB";
            this.carbPredictionCB.Size = new System.Drawing.Size(206, 33);
            this.carbPredictionCB.TabIndex = 1;
            this.carbPredictionCB.Text = "Carb Prediction";
            this.carbPredictionCB.UseVisualStyleBackColor = true;
            // 
            // insulinPredictionCB
            // 
            this.insulinPredictionCB.AutoSize = true;
            this.insulinPredictionCB.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.857143F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.insulinPredictionCB.Location = new System.Drawing.Point(64, 58);
            this.insulinPredictionCB.Name = "insulinPredictionCB";
            this.insulinPredictionCB.Size = new System.Drawing.Size(223, 33);
            this.insulinPredictionCB.TabIndex = 0;
            this.insulinPredictionCB.Text = "Insulin Prediction";
            this.insulinPredictionCB.UseVisualStyleBackColor = true;
            // 
            // groupbox2
            // 
            this.groupbox2.Controls.Add(this.label25);
            this.groupbox2.Controls.Add(this.I_PumpEbolus);
            this.groupbox2.Controls.Add(this.label1);
            this.groupbox2.Controls.Add(this.I_PumpBasal);
            this.groupbox2.Controls.Add(this.button3);
            this.groupbox2.Controls.Add(this.carbBolusIndicator);
            this.groupbox2.Controls.Add(this.label28);
            this.groupbox2.Controls.Add(this.userBolusIndicator);
            this.groupbox2.Controls.Add(this.label23);
            this.groupbox2.Controls.Add(this.correctionBolusIndicator);
            this.groupbox2.Controls.Add(this.basalIndicator);
            this.groupbox2.Controls.Add(this.label26);
            this.groupbox2.Controls.Add(this.BasalLabel);
            this.groupbox2.Location = new System.Drawing.Point(2688, 562);
            this.groupbox2.Name = "groupbox2";
            this.groupbox2.Size = new System.Drawing.Size(337, 451);
            this.groupbox2.TabIndex = 39;
            this.groupbox2.TabStop = false;
            this.groupbox2.Text = "Iteration decisions";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(27, 287);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(140, 25);
            this.label25.TabIndex = 39;
            this.label25.Text = "eBolus 60mins";
            // 
            // I_PumpEbolus
            // 
            this.I_PumpEbolus.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.I_PumpEbolus.Location = new System.Drawing.Point(32, 330);
            this.I_PumpEbolus.Mask = "0.00";
            this.I_PumpEbolus.Name = "I_PumpEbolus";
            this.I_PumpEbolus.Size = new System.Drawing.Size(100, 45);
            this.I_PumpEbolus.TabIndex = 38;
            this.I_PumpEbolus.Text = "00";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(188, 287);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 25);
            this.label1.TabIndex = 37;
            this.label1.Text = "Basal /h";
            // 
            // I_PumpBasal
            // 
            this.I_PumpBasal.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.14286F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.I_PumpBasal.Location = new System.Drawing.Point(193, 330);
            this.I_PumpBasal.Mask = "0.00";
            this.I_PumpBasal.Name = "I_PumpBasal";
            this.I_PumpBasal.Size = new System.Drawing.Size(100, 45);
            this.I_PumpBasal.TabIndex = 36;
            this.I_PumpBasal.Text = "024";
            this.I_PumpBasal.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.I_PumpBasal_MaskInputRejected);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(35, 399);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(261, 45);
            this.button3.TabIndex = 16;
            this.button3.Text = "Fail next action";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click_1);
            // 
            // carbBolusIndicator
            // 
            this.carbBolusIndicator.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.carbBolusIndicator.Location = new System.Drawing.Point(188, 192);
            this.carbBolusIndicator.Name = "carbBolusIndicator";
            this.carbBolusIndicator.Padding = new System.Windows.Forms.Padding(15);
            this.carbBolusIndicator.Size = new System.Drawing.Size(114, 57);
            this.carbBolusIndicator.TabIndex = 14;
            this.carbBolusIndicator.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(184, 158);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(109, 25);
            this.label28.TabIndex = 13;
            this.label28.Text = "Carb Bolus";
            // 
            // userBolusIndicator
            // 
            this.userBolusIndicator.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.userBolusIndicator.Location = new System.Drawing.Point(27, 192);
            this.userBolusIndicator.Name = "userBolusIndicator";
            this.userBolusIndicator.Padding = new System.Windows.Forms.Padding(15);
            this.userBolusIndicator.Size = new System.Drawing.Size(110, 57);
            this.userBolusIndicator.TabIndex = 12;
            this.userBolusIndicator.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(30, 158);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(107, 25);
            this.label23.TabIndex = 11;
            this.label23.Text = "User Bolus";
            // 
            // correctionBolusIndicator
            // 
            this.correctionBolusIndicator.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.correctionBolusIndicator.Location = new System.Drawing.Point(192, 84);
            this.correctionBolusIndicator.Name = "correctionBolusIndicator";
            this.correctionBolusIndicator.Padding = new System.Windows.Forms.Padding(15);
            this.correctionBolusIndicator.Size = new System.Drawing.Size(110, 57);
            this.correctionBolusIndicator.TabIndex = 9;
            this.correctionBolusIndicator.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // basalIndicator
            // 
            this.basalIndicator.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.basalIndicator.Location = new System.Drawing.Point(25, 84);
            this.basalIndicator.Name = "basalIndicator";
            this.basalIndicator.Padding = new System.Windows.Forms.Padding(15);
            this.basalIndicator.Size = new System.Drawing.Size(112, 57);
            this.basalIndicator.TabIndex = 8;
            this.basalIndicator.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(186, 50);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(102, 25);
            this.label26.TabIndex = 4;
            this.label26.Text = "Correction";
            // 
            // BasalLabel
            // 
            this.BasalLabel.AutoSize = true;
            this.BasalLabel.Location = new System.Drawing.Point(20, 50);
            this.BasalLabel.Name = "BasalLabel";
            this.BasalLabel.Size = new System.Drawing.Size(61, 25);
            this.BasalLabel.TabIndex = 3;
            this.BasalLabel.Text = "Basal";
            // 
            // LogBox
            // 
            this.LogBox.Font = new System.Drawing.Font("Courier New", 9.85F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LogBox.HideSelection = false;
            this.LogBox.Location = new System.Drawing.Point(13, 562);
            this.LogBox.Margin = new System.Windows.Forms.Padding(4);
            this.LogBox.Name = "LogBox";
            this.LogBox.Size = new System.Drawing.Size(1557, 393);
            this.LogBox.TabIndex = 38;
            this.LogBox.Text = "SafeLoop Studio Log v1.0";
            this.LogBox.TextChanged += new System.EventHandler(this.LogBox_TextChanged);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Right;
            this.splitContainer1.Location = new System.Drawing.Point(3080, 5);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.Results);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.timeoutButton);
            this.splitContainer1.Panel2.Controls.Add(this.refreshButton);
            this.splitContainer1.Panel2.Controls.Add(this.button7);
            this.splitContainer1.Panel2.Controls.Add(this.iterateOnceButton);
            this.splitContainer1.Panel2.Controls.Add(this.UpdateInterval);
            this.splitContainer1.Panel2.Controls.Add(this.CalculateButton);
            this.splitContainer1.Panel2.Controls.Add(this.resetButton);
            this.splitContainer1.Panel2.Controls.Add(this.ClearButton);
            this.splitContainer1.Size = new System.Drawing.Size(581, 2076);
            this.splitContainer1.SplitterDistance = 1719;
            this.splitContainer1.TabIndex = 15;
            // 
            // timeoutButton
            // 
            this.timeoutButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.timeoutButton.Enabled = false;
            this.timeoutButton.Location = new System.Drawing.Point(384, 53);
            this.timeoutButton.Margin = new System.Windows.Forms.Padding(4);
            this.timeoutButton.Name = "timeoutButton";
            this.timeoutButton.Size = new System.Drawing.Size(147, 59);
            this.timeoutButton.TabIndex = 18;
            this.timeoutButton.Text = "Timeout";
            this.timeoutButton.UseVisualStyleBackColor = true;
            this.timeoutButton.Click += new System.EventHandler(this.timeoutButton_Click);
            // 
            // refreshButton
            // 
            this.refreshButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.refreshButton.Enabled = false;
            this.refreshButton.Location = new System.Drawing.Point(384, 131);
            this.refreshButton.Margin = new System.Windows.Forms.Padding(4);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Size = new System.Drawing.Size(147, 59);
            this.refreshButton.TabIndex = 17;
            this.refreshButton.Text = "Re-Run";
            this.refreshButton.UseVisualStyleBackColor = true;
            this.refreshButton.Click += new System.EventHandler(this.button8_Click);
            // 
            // button7
            // 
            this.button7.Location = new System.Drawing.Point(67, 259);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(112, 55);
            this.button7.TabIndex = 16;
            this.button7.Text = "Test";
            this.button7.UseVisualStyleBackColor = true;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // iterateOnceButton
            // 
            this.iterateOnceButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.iterateOnceButton.Enabled = false;
            this.iterateOnceButton.Location = new System.Drawing.Point(215, 53);
            this.iterateOnceButton.Margin = new System.Windows.Forms.Padding(4);
            this.iterateOnceButton.Name = "iterateOnceButton";
            this.iterateOnceButton.Size = new System.Drawing.Size(142, 59);
            this.iterateOnceButton.TabIndex = 15;
            this.iterateOnceButton.Text = "Iterate once";
            this.iterateOnceButton.UseVisualStyleBackColor = true;
            this.iterateOnceButton.Click += new System.EventHandler(this.button3_Click);
            // 
            // splitContainer2
            // 
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.Location = new System.Drawing.Point(5, 5);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            this.splitContainer2.Panel1.Controls.Add(this.panel1);
            // 
            // splitContainer2.Panel2
            // 
            this.splitContainer2.Panel2.Controls.Add(this.OptionPanel);
            this.splitContainer2.Size = new System.Drawing.Size(3075, 2076);
            this.splitContainer2.SplitterDistance = 1022;
            this.splitContainer2.TabIndex = 18;
            // 
            // Status
            // 
            this.Status.ImageScalingSize = new System.Drawing.Size(28, 28);
            this.Status.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1});
            this.Status.Location = new System.Drawing.Point(5, 2081);
            this.Status.Name = "Status";
            this.Status.Size = new System.Drawing.Size(3656, 39);
            this.Status.TabIndex = 19;
            this.Status.Text = "SafeLoop";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(99, 30);
            this.toolStripStatusLabel1.Text = "SafeLoop";
            // 
            // button8
            // 
            this.button8.Location = new System.Drawing.Point(713, 454);
            this.button8.Name = "button8";
            this.button8.Size = new System.Drawing.Size(154, 52);
            this.button8.TabIndex = 36;
            this.button8.Text = "Bump Activity";
            this.button8.UseVisualStyleBackColor = true;
            this.button8.Click += new System.EventHandler(this.button8_Click_1);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(168F, 168F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(3666, 2125);
            this.Controls.Add(this.splitContainer2);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.Status);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "Main";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.Text = "Load Model";
            this.Load += new System.EventHandler(this.Main_Load);
            this.panel1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.Simulation.ResumeLayout(false);
            this.Results.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.UpdateInterval)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.OptionPanel.ResumeLayout(false);
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupbox2.ResumeLayout(false);
            this.groupbox2.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.Status.ResumeLayout(false);
            this.Status.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage Simulation;
        private System.Windows.Forms.TabPage InsulinEffect;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.GroupBox Results;
        public System.Windows.Forms.ListView Indicators;
        private System.Windows.Forms.ColumnHeader Header1;
        private System.Windows.Forms.ColumnHeader Header2;
        private System.Windows.Forms.TrackBar UpdateInterval;
        private System.Windows.Forms.Button resetButton;
        private System.Windows.Forms.Button CalculateButton;
        private System.Windows.Forms.Button ClearButton;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button OutlierBGButton;
        private System.Windows.Forms.Button MuteBGButton;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.MaskedTextBox I_BasalNeed;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.MaskedTextBox C_CIF;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.MaskedTextBox IP_ISF;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.MaskedTextBox C_Halftime;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.MaskedTextBox C_Peak;
        private System.Windows.Forms.Label labelx;
        private System.Windows.Forms.MaskedTextBox IP_Halftime;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.MaskedTextBox IP_Peak;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.RadioButton ModelStimuli;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.MaskedTextBox GlyIndexInput;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.MaskedTextBox CarbsText;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.MaskedTextBox BolusText;
        private System.Windows.Forms.Button BumpISFButton;
        private System.Windows.Forms.Button BGBumpButton;
        private System.Windows.Forms.RadioButton SinusStimuli;
        private System.Windows.Forms.RadioButton FlatLineStimuli;
        private System.Windows.Forms.RadioButton ZigZagStimuli;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.CheckBox freeFloatModelButton;
        private System.Windows.Forms.CheckBox smartBasalHoldButton;
        private System.Windows.Forms.CheckBox securityModelButton;
        private System.Windows.Forms.CheckBox loadModelButton;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.MaskedTextBox L_CIF;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.MaskedTextBox L_ISF;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.MaskedTextBox P_TARGET;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.MaskedTextBox CarbsAbsorptionHalftimeInput;
        private System.Windows.Forms.MaskedTextBox CarbsAbsorptionPeakInput;
        private System.Windows.Forms.MaskedTextBox CarbsAbsorptionPerHourInput;
        private System.Windows.Forms.MaskedTextBox PeakTime;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.MaskedTextBox Halflife;
        private System.Windows.Forms.Panel OptionPanel;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.RichTextBox LogBox;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.Button iterateOnceButton;
        private System.Windows.Forms.GroupBox groupbox2;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label BasalLabel;
        private System.Windows.Forms.Label basalIndicator;
        private System.Windows.Forms.Label correctionBolusIndicator;
        private System.Windows.Forms.Label userBolusIndicator;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label carbBolusIndicator;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.StatusStrip Status;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.CheckBox insulinPredictionCB;
        private System.Windows.Forms.CheckBox SynthPredictionCB;
        private System.Windows.Forms.CheckBox TrendPredictionCB;
        private System.Windows.Forms.CheckBox zeroBasalPredictionCB;
        private System.Windows.Forms.CheckBox basalPredictionCB;
        private System.Windows.Forms.CheckBox carbPredictionCB;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.CheckBox SynthZeroPredictionCB;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.MaskedTextBox I_PumpBasal;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.Button timeoutButton;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.RichTextBox decisionsBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.RichTextBox lastDecisionBox;
        private System.Windows.Forms.CheckBox testModelButton;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.MaskedTextBox I_PumpEbolus;
        private System.Windows.Forms.CheckBox glycoPredictionCB;
        private OxyPlot.WindowsForms.PlotView plotView;
        private System.Windows.Forms.CheckBox driftCheckbox;
        private System.Windows.Forms.Label ModulationLabel;
        private System.Windows.Forms.MaskedTextBox modulationText;
        private System.Windows.Forms.Button optimizerButton;
        private System.Windows.Forms.Button button8;
    }
}

