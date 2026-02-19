namespace Piza
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.lb_Title = new System.Windows.Forms.Label();
            this.gb_Size = new System.Windows.Forms.GroupBox();
            this.rb_Larg = new System.Windows.Forms.RadioButton();
            this.rb_Medum = new System.Windows.Forms.RadioButton();
            this.rb_Small = new System.Windows.Forms.RadioButton();
            this.gb_CrusType = new System.Windows.Forms.GroupBox();
            this.rb_ThinkCrust = new System.Windows.Forms.RadioButton();
            this.rb_ThinCruct = new System.Windows.Forms.RadioButton();
            this.gbToppings = new System.Windows.Forms.GroupBox();
            this.cb_CreenPeppers = new System.Windows.Forms.CheckBox();
            this.cb_Olives = new System.Windows.Forms.CheckBox();
            this.cb_Onion = new System.Windows.Forms.CheckBox();
            this.cb_Tomatoes = new System.Windows.Forms.CheckBox();
            this.cb_Mushroms = new System.Windows.Forms.CheckBox();
            this.cb_ExtraChees = new System.Windows.Forms.CheckBox();
            this.gb_WhereToEat = new System.Windows.Forms.GroupBox();
            this.rb_TikeOut = new System.Windows.Forms.RadioButton();
            this.rb_EatIn = new System.Windows.Forms.RadioButton();
            this.bt_OrderPizza = new System.Windows.Forms.Button();
            this.bt_ReseteForm = new System.Windows.Forms.Button();
            this.gb_OrderSummary = new System.Windows.Forms.GroupBox();
            this.Lb_TotalPrice = new System.Windows.Forms.Label();
            this.lb_WhereToEat = new System.Windows.Forms.Label();
            this.lb_CrustType = new System.Windows.Forms.Label();
            this.lb_Toppigs = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lb_Size = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gb_Size.SuspendLayout();
            this.gb_CrusType.SuspendLayout();
            this.gbToppings.SuspendLayout();
            this.gb_WhereToEat.SuspendLayout();
            this.gb_OrderSummary.SuspendLayout();
            this.SuspendLayout();
            // 
            // lb_Title
            // 
            this.lb_Title.AutoSize = true;
            this.lb_Title.Font = new System.Drawing.Font("Times New Roman", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_Title.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lb_Title.Location = new System.Drawing.Point(215, 9);
            this.lb_Title.Name = "lb_Title";
            this.lb_Title.Size = new System.Drawing.Size(406, 45);
            this.lb_Title.TabIndex = 0;
            this.lb_Title.Text = "MAKE YOUR PIZZA";
            // 
            // gb_Size
            // 
            this.gb_Size.Controls.Add(this.rb_Larg);
            this.gb_Size.Controls.Add(this.rb_Medum);
            this.gb_Size.Controls.Add(this.rb_Small);
            this.gb_Size.Location = new System.Drawing.Point(32, 89);
            this.gb_Size.Name = "gb_Size";
            this.gb_Size.Size = new System.Drawing.Size(129, 113);
            this.gb_Size.TabIndex = 1;
            this.gb_Size.TabStop = false;
            this.gb_Size.Text = "Size";
            // 
            // rb_Larg
            // 
            this.rb_Larg.AutoSize = true;
            this.rb_Larg.Location = new System.Drawing.Point(0, 77);
            this.rb_Larg.Name = "rb_Larg";
            this.rb_Larg.Size = new System.Drawing.Size(56, 21);
            this.rb_Larg.TabIndex = 2;
            this.rb_Larg.TabStop = true;
            this.rb_Larg.Tag = "40";
            this.rb_Larg.Text = "Larg";
            this.rb_Larg.UseVisualStyleBackColor = true;
            this.rb_Larg.CheckedChanged += new System.EventHandler(this.rb_Larg_CheckedChanged);
            // 
            // rb_Medum
            // 
            this.rb_Medum.AutoSize = true;
            this.rb_Medum.Location = new System.Drawing.Point(0, 50);
            this.rb_Medum.Name = "rb_Medum";
            this.rb_Medum.Size = new System.Drawing.Size(74, 21);
            this.rb_Medum.TabIndex = 1;
            this.rb_Medum.TabStop = true;
            this.rb_Medum.Tag = "30";
            this.rb_Medum.Text = "Medum";
            this.rb_Medum.UseVisualStyleBackColor = true;
            this.rb_Medum.CheckedChanged += new System.EventHandler(this.rb_Medum_CheckedChanged);
            // 
            // rb_Small
            // 
            this.rb_Small.AutoSize = true;
            this.rb_Small.Location = new System.Drawing.Point(0, 23);
            this.rb_Small.Name = "rb_Small";
            this.rb_Small.Size = new System.Drawing.Size(60, 21);
            this.rb_Small.TabIndex = 0;
            this.rb_Small.TabStop = true;
            this.rb_Small.Tag = "20";
            this.rb_Small.Text = "Small";
            this.rb_Small.UseVisualStyleBackColor = true;
            this.rb_Small.CheckedChanged += new System.EventHandler(this.rb_Small_CheckedChanged);
            // 
            // gb_CrusType
            // 
            this.gb_CrusType.Controls.Add(this.rb_ThinkCrust);
            this.gb_CrusType.Controls.Add(this.rb_ThinCruct);
            this.gb_CrusType.Location = new System.Drawing.Point(39, 236);
            this.gb_CrusType.Name = "gb_CrusType";
            this.gb_CrusType.Size = new System.Drawing.Size(122, 94);
            this.gb_CrusType.TabIndex = 2;
            this.gb_CrusType.TabStop = false;
            this.gb_CrusType.Text = "Crust Type";
            // 
            // rb_ThinkCrust
            // 
            this.rb_ThinkCrust.AutoSize = true;
            this.rb_ThinkCrust.Location = new System.Drawing.Point(0, 67);
            this.rb_ThinkCrust.Name = "rb_ThinkCrust";
            this.rb_ThinkCrust.Size = new System.Drawing.Size(99, 21);
            this.rb_ThinkCrust.TabIndex = 4;
            this.rb_ThinkCrust.TabStop = true;
            this.rb_ThinkCrust.Tag = "10";
            this.rb_ThinkCrust.Text = "Think Crust";
            this.rb_ThinkCrust.UseVisualStyleBackColor = true;
            this.rb_ThinkCrust.CheckedChanged += new System.EventHandler(this.rb_ThinkCrust_CheckedChanged);
            // 
            // rb_ThinCruct
            // 
            this.rb_ThinCruct.AutoSize = true;
            this.rb_ThinCruct.Location = new System.Drawing.Point(0, 40);
            this.rb_ThinCruct.Name = "rb_ThinCruct";
            this.rb_ThinCruct.Size = new System.Drawing.Size(92, 21);
            this.rb_ThinCruct.TabIndex = 3;
            this.rb_ThinCruct.TabStop = true;
            this.rb_ThinCruct.Tag = "0";
            this.rb_ThinCruct.Text = "Thin Crust";
            this.rb_ThinCruct.UseVisualStyleBackColor = true;
            this.rb_ThinCruct.CheckedChanged += new System.EventHandler(this.rb_ThinCruct_CheckedChanged);
            // 
            // gbToppings
            // 
            this.gbToppings.Controls.Add(this.cb_CreenPeppers);
            this.gbToppings.Controls.Add(this.cb_Olives);
            this.gbToppings.Controls.Add(this.cb_Onion);
            this.gbToppings.Controls.Add(this.cb_Tomatoes);
            this.gbToppings.Controls.Add(this.cb_Mushroms);
            this.gbToppings.Controls.Add(this.cb_ExtraChees);
            this.gbToppings.Location = new System.Drawing.Point(241, 89);
            this.gbToppings.Name = "gbToppings";
            this.gbToppings.Size = new System.Drawing.Size(261, 113);
            this.gbToppings.TabIndex = 2;
            this.gbToppings.TabStop = false;
            this.gbToppings.Text = "TOPPINGS :";
            // 
            // cb_CreenPeppers
            // 
            this.cb_CreenPeppers.AutoSize = true;
            this.cb_CreenPeppers.Location = new System.Drawing.Point(123, 77);
            this.cb_CreenPeppers.Name = "cb_CreenPeppers";
            this.cb_CreenPeppers.Size = new System.Drawing.Size(119, 21);
            this.cb_CreenPeppers.TabIndex = 10;
            this.cb_CreenPeppers.Tag = "5";
            this.cb_CreenPeppers.Text = "Creen Peppers";
            this.cb_CreenPeppers.UseVisualStyleBackColor = true;
            this.cb_CreenPeppers.CheckedChanged += new System.EventHandler(this.cb_CreenPeppers_CheckedChanged);
            // 
            // cb_Olives
            // 
            this.cb_Olives.AutoSize = true;
            this.cb_Olives.Location = new System.Drawing.Point(123, 50);
            this.cb_Olives.Name = "cb_Olives";
            this.cb_Olives.Size = new System.Drawing.Size(65, 21);
            this.cb_Olives.TabIndex = 9;
            this.cb_Olives.Tag = "5";
            this.cb_Olives.Text = "Olives";
            this.cb_Olives.UseVisualStyleBackColor = true;
            this.cb_Olives.CheckedChanged += new System.EventHandler(this.cb_Olives_CheckedChanged);
            // 
            // cb_Onion
            // 
            this.cb_Onion.AutoSize = true;
            this.cb_Onion.Location = new System.Drawing.Point(123, 23);
            this.cb_Onion.Name = "cb_Onion";
            this.cb_Onion.Size = new System.Drawing.Size(66, 21);
            this.cb_Onion.TabIndex = 8;
            this.cb_Onion.Tag = "5";
            this.cb_Onion.Text = "Onion";
            this.cb_Onion.UseVisualStyleBackColor = true;
            this.cb_Onion.CheckedChanged += new System.EventHandler(this.cb_Onion_CheckedChanged);
            // 
            // cb_Tomatoes
            // 
            this.cb_Tomatoes.AutoSize = true;
            this.cb_Tomatoes.Location = new System.Drawing.Point(6, 78);
            this.cb_Tomatoes.Name = "cb_Tomatoes";
            this.cb_Tomatoes.Size = new System.Drawing.Size(91, 21);
            this.cb_Tomatoes.TabIndex = 7;
            this.cb_Tomatoes.Tag = "5";
            this.cb_Tomatoes.Text = "Tomatoes";
            this.cb_Tomatoes.UseVisualStyleBackColor = true;
            this.cb_Tomatoes.CheckedChanged += new System.EventHandler(this.cb_Tomatoes_CheckedChanged);
            // 
            // cb_Mushroms
            // 
            this.cb_Mushroms.AutoSize = true;
            this.cb_Mushroms.Location = new System.Drawing.Point(6, 50);
            this.cb_Mushroms.Name = "cb_Mushroms";
            this.cb_Mushroms.Size = new System.Drawing.Size(93, 21);
            this.cb_Mushroms.TabIndex = 6;
            this.cb_Mushroms.Tag = "5";
            this.cb_Mushroms.Text = "Mushroms";
            this.cb_Mushroms.UseVisualStyleBackColor = true;
            this.cb_Mushroms.CheckedChanged += new System.EventHandler(this.cb_Mushroms_CheckedChanged);
            // 
            // cb_ExtraChees
            // 
            this.cb_ExtraChees.AutoSize = true;
            this.cb_ExtraChees.Location = new System.Drawing.Point(6, 23);
            this.cb_ExtraChees.Name = "cb_ExtraChees";
            this.cb_ExtraChees.Size = new System.Drawing.Size(104, 21);
            this.cb_ExtraChees.TabIndex = 5;
            this.cb_ExtraChees.Tag = "5";
            this.cb_ExtraChees.Text = "Extra Chees";
            this.cb_ExtraChees.UseVisualStyleBackColor = true;
            this.cb_ExtraChees.CheckedChanged += new System.EventHandler(this.cb_ExtraChees_CheckedChanged);
            // 
            // gb_WhereToEat
            // 
            this.gb_WhereToEat.Controls.Add(this.rb_TikeOut);
            this.gb_WhereToEat.Controls.Add(this.rb_EatIn);
            this.gb_WhereToEat.Location = new System.Drawing.Point(264, 236);
            this.gb_WhereToEat.Name = "gb_WhereToEat";
            this.gb_WhereToEat.Size = new System.Drawing.Size(165, 72);
            this.gb_WhereToEat.TabIndex = 3;
            this.gb_WhereToEat.TabStop = false;
            this.gb_WhereToEat.Text = "Where To Eat :";
            // 
            // rb_TikeOut
            // 
            this.rb_TikeOut.AutoSize = true;
            this.rb_TikeOut.Location = new System.Drawing.Point(79, 40);
            this.rb_TikeOut.Name = "rb_TikeOut";
            this.rb_TikeOut.Size = new System.Drawing.Size(80, 21);
            this.rb_TikeOut.TabIndex = 12;
            this.rb_TikeOut.TabStop = true;
            this.rb_TikeOut.Text = "Tike Out";
            this.rb_TikeOut.UseVisualStyleBackColor = true;
            this.rb_TikeOut.CheckedChanged += new System.EventHandler(this.rb_TikeOut_CheckedChanged);
            // 
            // rb_EatIn
            // 
            this.rb_EatIn.AutoSize = true;
            this.rb_EatIn.Location = new System.Drawing.Point(4, 40);
            this.rb_EatIn.Name = "rb_EatIn";
            this.rb_EatIn.Size = new System.Drawing.Size(65, 21);
            this.rb_EatIn.TabIndex = 11;
            this.rb_EatIn.TabStop = true;
            this.rb_EatIn.Text = "Eat In";
            this.rb_EatIn.UseVisualStyleBackColor = true;
            this.rb_EatIn.CheckedChanged += new System.EventHandler(this.rb_EatIn_CheckedChanged);
            // 
            // bt_OrderPizza
            // 
            this.bt_OrderPizza.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.bt_OrderPizza.FlatAppearance.BorderSize = 5;
            this.bt_OrderPizza.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.bt_OrderPizza.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.bt_OrderPizza.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bt_OrderPizza.Location = new System.Drawing.Point(223, 350);
            this.bt_OrderPizza.Name = "bt_OrderPizza";
            this.bt_OrderPizza.Size = new System.Drawing.Size(109, 55);
            this.bt_OrderPizza.TabIndex = 13;
            this.bt_OrderPizza.Text = "Order Pizza";
            this.bt_OrderPizza.UseVisualStyleBackColor = true;
            this.bt_OrderPizza.Click += new System.EventHandler(this.bt_OrderPizza_Click);
            // 
            // bt_ReseteForm
            // 
            this.bt_ReseteForm.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.bt_ReseteForm.FlatAppearance.BorderSize = 5;
            this.bt_ReseteForm.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Gray;
            this.bt_ReseteForm.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Black;
            this.bt_ReseteForm.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bt_ReseteForm.Location = new System.Drawing.Point(353, 350);
            this.bt_ReseteForm.Name = "bt_ReseteForm";
            this.bt_ReseteForm.Size = new System.Drawing.Size(109, 55);
            this.bt_ReseteForm.TabIndex = 14;
            this.bt_ReseteForm.Text = "Reset Form";
            this.bt_ReseteForm.UseVisualStyleBackColor = true;
            this.bt_ReseteForm.Click += new System.EventHandler(this.bt_ReseteForm_Click);
            // 
            // gb_OrderSummary
            // 
            this.gb_OrderSummary.Controls.Add(this.Lb_TotalPrice);
            this.gb_OrderSummary.Controls.Add(this.lb_WhereToEat);
            this.gb_OrderSummary.Controls.Add(this.lb_CrustType);
            this.gb_OrderSummary.Controls.Add(this.lb_Toppigs);
            this.gb_OrderSummary.Controls.Add(this.label7);
            this.gb_OrderSummary.Controls.Add(this.lb_Size);
            this.gb_OrderSummary.Controls.Add(this.label5);
            this.gb_OrderSummary.Controls.Add(this.label4);
            this.gb_OrderSummary.Controls.Add(this.label3);
            this.gb_OrderSummary.Controls.Add(this.label2);
            this.gb_OrderSummary.Controls.Add(this.label1);
            this.gb_OrderSummary.Location = new System.Drawing.Point(534, 102);
            this.gb_OrderSummary.Name = "gb_OrderSummary";
            this.gb_OrderSummary.Size = new System.Drawing.Size(252, 303);
            this.gb_OrderSummary.TabIndex = 6;
            this.gb_OrderSummary.TabStop = false;
            this.gb_OrderSummary.Text = "Order Summary";
            // 
            // Lb_TotalPrice
            // 
            this.Lb_TotalPrice.AutoSize = true;
            this.Lb_TotalPrice.Font = new System.Drawing.Font("Tempus Sans ITC", 36F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lb_TotalPrice.ForeColor = System.Drawing.Color.Lime;
            this.Lb_TotalPrice.Location = new System.Drawing.Point(131, 225);
            this.Lb_TotalPrice.Name = "Lb_TotalPrice";
            this.Lb_TotalPrice.Size = new System.Drawing.Size(115, 78);
            this.Lb_TotalPrice.TabIndex = 10;
            this.Lb_TotalPrice.Text = "0 $";
            // 
            // lb_WhereToEat
            // 
            this.lb_WhereToEat.AutoSize = true;
            this.lb_WhereToEat.Location = new System.Drawing.Point(131, 193);
            this.lb_WhereToEat.Name = "lb_WhereToEat";
            this.lb_WhereToEat.Size = new System.Drawing.Size(13, 17);
            this.lb_WhereToEat.TabIndex = 9;
            this.lb_WhereToEat.Text = ":";
            // 
            // lb_CrustType
            // 
            this.lb_CrustType.AutoSize = true;
            this.lb_CrustType.Location = new System.Drawing.Point(131, 161);
            this.lb_CrustType.Name = "lb_CrustType";
            this.lb_CrustType.Size = new System.Drawing.Size(13, 17);
            this.lb_CrustType.TabIndex = 8;
            this.lb_CrustType.Text = ":";
            // 
            // lb_Toppigs
            // 
            this.lb_Toppigs.AutoSize = true;
            this.lb_Toppigs.Location = new System.Drawing.Point(131, 64);
            this.lb_Toppigs.Name = "lb_Toppigs";
            this.lb_Toppigs.Size = new System.Drawing.Size(13, 17);
            this.lb_Toppigs.TabIndex = 7;
            this.lb_Toppigs.Text = ":";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(127, 87);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(0, 17);
            this.label7.TabIndex = 6;
            // 
            // lb_Size
            // 
            this.lb_Size.AutoSize = true;
            this.lb_Size.Location = new System.Drawing.Point(127, 34);
            this.lb_Size.Name = "lb_Size";
            this.lb_Size.Size = new System.Drawing.Size(17, 17);
            this.lb_Size.TabIndex = 5;
            this.lb_Size.Text = " :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 246);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(91, 17);
            this.label5.TabIndex = 4;
            this.label5.Text = "TOTAL PRICE";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 193);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 17);
            this.label4.TabIndex = 3;
            this.label4.Text = "WHERE TO EAT ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 161);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "CRUST TYPE";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 64);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "TOPPINGS";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(20, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "SIZE";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(884, 450);
            this.Controls.Add(this.gb_OrderSummary);
            this.Controls.Add(this.bt_ReseteForm);
            this.Controls.Add(this.bt_OrderPizza);
            this.Controls.Add(this.gb_WhereToEat);
            this.Controls.Add(this.gbToppings);
            this.Controls.Add(this.gb_CrusType);
            this.Controls.Add(this.gb_Size);
            this.Controls.Add(this.lb_Title);
            this.Name = "Form1";
            this.Text = "PIZZA ORDER";
            this.gb_Size.ResumeLayout(false);
            this.gb_Size.PerformLayout();
            this.gb_CrusType.ResumeLayout(false);
            this.gb_CrusType.PerformLayout();
            this.gbToppings.ResumeLayout(false);
            this.gbToppings.PerformLayout();
            this.gb_WhereToEat.ResumeLayout(false);
            this.gb_WhereToEat.PerformLayout();
            this.gb_OrderSummary.ResumeLayout(false);
            this.gb_OrderSummary.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lb_Title;
        private System.Windows.Forms.GroupBox gb_Size;
        private System.Windows.Forms.RadioButton rb_Larg;
        private System.Windows.Forms.RadioButton rb_Medum;
        private System.Windows.Forms.RadioButton rb_Small;
        private System.Windows.Forms.GroupBox gb_CrusType;
        private System.Windows.Forms.RadioButton rb_ThinkCrust;
        private System.Windows.Forms.RadioButton rb_ThinCruct;
        private System.Windows.Forms.GroupBox gbToppings;
        private System.Windows.Forms.CheckBox cb_ExtraChees;
        private System.Windows.Forms.CheckBox cb_CreenPeppers;
        private System.Windows.Forms.CheckBox cb_Olives;
        private System.Windows.Forms.CheckBox cb_Onion;
        private System.Windows.Forms.CheckBox cb_Tomatoes;
        private System.Windows.Forms.CheckBox cb_Mushroms;
        private System.Windows.Forms.GroupBox gb_WhereToEat;
        private System.Windows.Forms.RadioButton rb_TikeOut;
        private System.Windows.Forms.RadioButton rb_EatIn;
        private System.Windows.Forms.Button bt_OrderPizza;
        private System.Windows.Forms.Button bt_ReseteForm;
        private System.Windows.Forms.GroupBox gb_OrderSummary;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label Lb_TotalPrice;
        private System.Windows.Forms.Label lb_WhereToEat;
        private System.Windows.Forms.Label lb_CrustType;
        private System.Windows.Forms.Label lb_Toppigs;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lb_Size;
    }
}

