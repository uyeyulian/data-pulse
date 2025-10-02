using System;
using System.Drawing;
using System.Windows.Forms;

public class MainForm : Form
{
    private Button btnStart;
    private Button btnStop;
    private DataPoller? poller;

    public MainForm()
    {
        this.Text = "Monitoring App";
        this.Size = new Size(300, 150);

        btnStart = new Button { Text = "Start", Location = new Point(30, 30), Size = new Size(100, 30) };
        btnStop = new Button { Text = "Stop", Location = new Point(150, 30), Size = new Size(100, 30), Enabled = false };

        btnStart.Click += (s, e) =>
        {
            try
            {
                var config = ConfigReader.Load();

                if (config.Mode == "polling")
                {
                    poller = new DataPoller(config);
                    poller.Start();
                    Logger.Info("Started in Polling mode.");
                }
                else if (config.Mode == "kafka")
                {
                    Task.Run(() =>
                    {
                        var kafka = new KafkaConsumer(config);
                        kafka.Start();
                    });
                    Logger.Info("Started in Kafka mode.");
                }

                btnStart.Enabled = false;
                btnStop.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Startup error: {ex.Message}");
            }
        };


        btnStop.Click += (s, e) =>
        {
            poller?.Stop();
            btnStart.Enabled = true;
            btnStop.Enabled = false;
        };

        Controls.Add(btnStart);
        Controls.Add(btnStop);
    }
}