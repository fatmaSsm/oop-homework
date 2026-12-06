namespace AnimalSoundApp
{
    public partial class Form1 : Form
    {
        // recorded animals are kept in Animal (abstract class) type
        List<AnimalSoundAppClasses.Animal> animals = new List<AnimalSoundAppClasses.Animal>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;
        }

        // Make Sound and Record
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0 || string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please select an animal and enter a name.", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AnimalSoundAppClasses.Animal animal;
            if (comboBox1.Text == "Dog")
            {
                AnimalSoundAppClasses.Dog entity = new AnimalSoundAppClasses.Dog();
                animal = entity;
            }
            else
            {
                AnimalSoundAppClasses.Duck entity = new AnimalSoundAppClasses.Duck();
                animal = entity;
            }

            animal.Name = textBox1.Text;
            label3.Text = animal.Name + ": " + animal.MakeSound();

            animals.Add(animal);
            listBox1.Items.Add(animal.GetInfo());
            textBox1.Clear();
        }

        // Play Selected
        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a recording from the list.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // we don't know if it is a dog or a duck, MakeSound() works for both
            AnimalSoundAppClasses.Animal animal = animals[listBox1.SelectedIndex];
            label3.Text = "Playing -> " + animal.Name + ": " + animal.MakeSound();
        }
    }
}
