namespace TransportApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
        }

        // creates Bus or Metro and returns it as ITransportVehicle
        private TransportAppClasses.ITransportVehicle? GetVehicle()
        {
            if (comboBox1.SelectedIndex == 0)
            {
                MessageBox.Show("Please select a vehicle type.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            int routeNo, capacity;
            if (!int.TryParse(textBox1.Text, out routeNo) || !int.TryParse(textBox2.Text, out capacity))
            {
                MessageBox.Show("Please enter a number for route no and capacity.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            TransportAppClasses.ITransportVehicle vehicle;
            if (comboBox1.Text == "Bus")
            {
                TransportAppClasses.Bus entity = new TransportAppClasses.Bus(routeNo, capacity);
                vehicle = entity;
            }
            else
            {
                TransportAppClasses.Metro entity = new TransportAppClasses.Metro(routeNo, capacity);
                vehicle = entity;
            }

            return vehicle;
        }

        // Take Passenger
        private void button1_Click(object sender, EventArgs e)
        {
            TransportAppClasses.ITransportVehicle? vehicle = GetVehicle();
            if (vehicle != null)
                listBox1.Items.Add(vehicle.TakePassenger());
        }

        // Collect Fare
        private void button2_Click(object sender, EventArgs e)
        {
            TransportAppClasses.ITransportVehicle? vehicle = GetVehicle();
            if (vehicle != null)
            {
                decimal fare = vehicle.CollectFare();
                listBox1.Items.Add($"{comboBox1.Text} fare collected: {fare} TL");
            }
        }

        // Show Info
        private void button3_Click(object sender, EventArgs e)
        {
            TransportAppClasses.ITransportVehicle? vehicle = GetVehicle();
            if (vehicle != null)
                listBox1.Items.Add(vehicle.ShowInfo());
        }
    }
}
