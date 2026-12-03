using System.Windows.Forms;

namespace IV.Forms
{
    public partial class About : Form
    {
        public About()
        {
            InitializeComponent();
        }

        private void About_Load(object sender, System.EventArgs e)
        {
            string changelog =
            "\r\n* v1.1.0.3 \r\n" +
            "- 最前面表示の実装\r\n" +
            "- Costura.Fodyによるxmlの埋め込み\r\n" +
            "- アフィン変換を 拡大/縮小時 に固定\r\n" +
            "- 画面位置のリセットボタンを配置\r\n" +
            "- 再起動の実装\r\n\r\n" +
            "* v1.1.0.4\r\n" +
            "- About-Formに作者情報とChangelogの追加\r\n" +
            "- 画像の Copy&Paste に対応";

            changelogBox.Text = changelog;
        }
    }
}
