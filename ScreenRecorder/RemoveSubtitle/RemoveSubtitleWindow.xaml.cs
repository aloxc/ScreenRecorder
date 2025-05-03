using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Media.Imaging;
using ScreenRecorder.Extension;
using FFmpeg = Xabe.FFmpeg.FFmpeg;
using System.Windows.Media.Imaging;
using System.Linq;
using FFmpeg.AutoGen;
using Xabe.FFmpeg;
using System.Diagnostics;
using SharpDX.DXGI;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;
using Path = System.IO.Path;
using System.Security.Cryptography;
using System.Reflection;
using System.Windows.Documents;
using System.Collections.Generic;
namespace ScreenRecorder.RemoveSubtitle
{
    /// <summary>
    /// RemoveSubtitleWindow.xaml 的交互逻辑
    /// </summary>
    public partial class RemoveSubtitleWindow : Window
    {
        private static RemoveSubtitleWindow _instance;
        private static readonly object SyncRoot = new object();
        public static bool HasWindow = false;
        private string videoPath;
        private int frameCount = 0;
        private float scale = 1;

        public RemoveSubtitleWindow()
        {
            InitializeComponent();
            Closed += (S, E) =>
            {
                _instance = null;
                HasWindow = false;
            };
           
        }

        async void ResetPicbox_Click(object Sender, RoutedEventArgs Args)
        {
            var imagePath = await GetThumbnailAsync();
            var image = Bitmap.FromFile(imagePath);
            lblFilePath.Content = this.videoPath;
            int maxWidth = 1280;
            int w = image.Width;
            int h = image.Height;
            scale = (float)maxWidth / (float)w;
            w = maxWidth;
            h = (int)(h * scale);
            var scaleImage = ScaleImage(image, w, h);
            picBox.Image = scaleImage;
            picBox.Height = h;
            picBox.Width = w;
            this.Width = w;
            this.Height = h + 30;
            picBox.Focus();
        }

        public static readonly string imageFileStart = "Snipaste";
        public static string FindFilePath(string file, string localPath)
        {
            file = Environment.ExpandEnvironmentVariables(file);
            if (!File.Exists(file))
            {
                if (System.IO.Path.GetDirectoryName(file) == String.Empty)
                {
                    foreach (string test in (Environment.GetEnvironmentVariable("PATH") ?? "").Split(';'))
                    {
                        string path = test.Trim();
                        if (!string.IsNullOrEmpty(path) && File.Exists(path = System.IO.Path.Combine(path, file)))
                            return Path.GetFullPath(path);
                    }
                }

                file = Path.Combine(localPath, file);
                if (File.Exists(file)) return file;

                return $"[{Path.GetFileName(file)}] not found.";
            }

            return Path.GetFullPath(file);
        }
        public async Task<string> GetThumbnailAsync()
        {
            // 获取视频信息
            var mediaInfo = await Xabe.FFmpeg.FFmpeg.GetMediaInfo(videoPath);

            // 生成临时文件路径
            string outputPath = Path.Combine("./", imageFileStart + Guid.NewGuid() + ".png");
            //currentImageFile = "./" + imageFileStart + Convert.ToInt64(ts.TotalMilliseconds).ToString() + ".jpg";
            Random random = new Random();
            double duration = mediaInfo.Duration.TotalSeconds;
            // 执行截图
            await Xabe.FFmpeg.FFmpeg
                .Conversions.New()
                .AddStream(mediaInfo.VideoStreams.First().SetCodec(Xabe.FFmpeg.VideoCodec.png))
                .ExtractNthFrame(random.Next(this.frameCount), (num)=> outputPath)
                .SetOutput(outputPath)
                .Start();
            return outputPath;
        }
        private void GetVideoFrameCount()
        {
            string param =
                    " -v error -select_streams v:0 -count_frames -show_entries stream=nb_read_frames -print_format csv \""
                    + this.videoPath
                    + "\"";
            string ExePath = @"ffprobe.exe"; //Python 解释器路径
            ProcessStartInfo startInfo = new ProcessStartInfo(ExePath, param)
            {
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
            };
            using (Process process = new Process())
            {
                process.StartInfo = startInfo;
                process.Start();
                //读取 Python 脚本的输出
                string output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();
                Console.WriteLine($"Output from Python script: {output}");
                string ax = "stream,";
                if (output.Contains(ax))
                {
                    frameCount = int.Parse(output.Replace(ax, "").Trim());
                }
                else
                {
                    AppManager.Instance._notificationManager.Show(
                        "视频有问题：\n" + output
                    );
                    return;
                }
            }
        }

        void OKButton_Click(object Sender, RoutedEventArgs Args)
        {
            if (maskX == 0 && maskY == 0 && maskWidth == 0 && maskHeight == 0)
            {
                System.Windows.MessageBox.Show("未选择字幕区域！");
            }
            else {
                List<object> infos = new List<object> { this.videoPath ,this.maskX,this.maskY,this.maskWidth,this.maskHeight};
                AppCommands.Instance.RemoveSubtitleCommand.ExecuteIfCan(infos);
                Close();
            }
        }

        void OpenVideo_Click(object Sender, RoutedEventArgs Args) {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            string filter = "视频文件(*.mp4)|*.mp4";
            openFileDialog.Filter = filter;
            openFileDialog.RestoreDirectory = true;
            openFileDialog.FilterIndex = 1;
            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                this.videoPath = openFileDialog.FileName;
                this.GetVideoFrameCount();
                this.ResetPicbox_Click(null, null);
            }
            else
            {
                return;
            }

        }

        void CloseButton_Click(object Sender, RoutedEventArgs Args)
        {
            Close();
        }

        /// <summary>
        /// 缩放图像到指定的宽度和高度，保持纵横比（如果保持纵横比，则可能不完全达到指定的尺寸）
        /// </summary>
        /// <param name="originalImage">原始图像</param>
        /// <param name="targetWidth">目标宽度</param>
        /// <param name="targetHeight">目标高度</param>
        /// <param name="preserveAspectRatio">是否保持纵横比</param>
        /// <returns>缩放后的图像</returns>
        static System.Drawing.Image ScaleImage(
            System.Drawing.Image originalImage,
            int targetWidth,
            int targetHeight
        )
        {
            // 创建目标大小的Bitmap
            int newWidth = targetWidth;
            int newHeight = targetHeight;

            // 创建新的Bitmap
            using (Bitmap resizedBitmap = new Bitmap(newWidth, newHeight))
            {
                // 设置高质量插值模式，避免图像失真
                using (Graphics graphics = Graphics.FromImage(resizedBitmap))
                {
                    graphics.CompositingQuality = CompositingQuality.HighQuality;
                    graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    graphics.SmoothingMode = SmoothingMode.HighQuality;

                    // 执行缩放绘制
                    graphics.DrawImage(originalImage, 0, 0, newWidth, newHeight);
                }

                // 返回缩放后的图像
                return resizedBitmap.Clone() as System.Drawing.Image;
            }
        }

        public static RemoveSubtitleWindow Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (SyncRoot)
                    {
                        if (_instance == null)
                        {
                            _instance = new RemoveSubtitleWindow();
                        }
                    }
                }

                return _instance;
            }
        }

        public static void ShowInstance(string path = null)
        {
            HasWindow = true;
            Instance.ShowAndFocus();
            if (path != null) { 
                Instance.videoPath = path;
                Instance.GetVideoFrameCount();
                Instance.ResetPicbox_Click(null,null);
            }
        }

        //需要做水印处理的x
        private int maskX = 0;

        //需要做水印处理的y
        private int maskY = 0;

        //需要做水印处理的width
        private int maskWidth = 0;

        //需要做水印处理的height
        private int maskHeight = 0;
        System.Drawing.Point startPoint; //起始点
        System.Drawing.Point endPoint; //结束点
        bool blnDraw;
        bool read = true;
        bool draw = false;

        private void picBox_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            if (read == false)
                return;
            PictureBox pic = sender as PictureBox;
            System.Drawing.Pen pen = new System.Drawing.Pen(System.Drawing.Color.Red, 3);
            pen.DashStyle = System.Drawing.Drawing2D.DashStyle.DashDot; //绘制线的格式
            if (blnDraw)
            {
                maskX = Math.Min(startPoint.X, endPoint.X);
                maskY = Math.Min(startPoint.Y, endPoint.Y);
                maskWidth = Math.Abs(startPoint.X - endPoint.X);
                maskHeight = Math.Abs(startPoint.Y - endPoint.Y);
                e.Graphics.DrawRectangle(pen, maskX, maskY, maskWidth, maskHeight);
                draw = true;
                blnDraw = true;
                maskX = (int)(maskX / this.scale);
                maskY = (int)(maskY / this.scale);
                maskWidth = (int)(maskWidth / this.scale);
                maskHeight = (int)(maskHeight / this.scale);
                Console.WriteLine(
                    "画完了"
                        + "\tmaskX:"
                        + maskX
                        + "\tmaskY:"
                        + maskY
                        + "\tmaskWidth:"
                        + maskWidth
                        + "\tmaskHeight:"
                        + maskHeight
                );
            }
            pen.Dispose();
        }

        private void picBox_MouseDown(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                startPoint = e.Location;
                blnDraw = true;
            }
        }

        private void picBox_MouseUp(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                endPoint = e.Location;
                blnDraw = false;
            }
        }

        private void picBox_MouseMove(object sender, System.Windows.Forms.MouseEventArgs e)
        {
            if (blnDraw)
            {
                if (e.Button != MouseButtons.Left)
                    return;
                endPoint = e.Location;
                picBox.Invalidate(); //此代码不可省略
            }
        }
    }
}
