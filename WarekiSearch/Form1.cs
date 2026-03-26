using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WarekiSearch
{
    public partial class Form1 : Form
    {
        // 辞書データをフォーム全体で利用できるようにメンバー変数として宣言
        Dictionary<string, string> warekiMap = new Dictionary<string, string>();

        // コンストラクタ
        public Form1()
        {
            InitializeComponent();
            LoadWarekiData();   // 辞書データを読み込むメソッドを加える
        }

        // .NETにおける辞書データ読み込みの仕組み
        void LoadWarekiData()
        {
            try
            {
                // wareki.csv ファイルのパス
                string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wareki.csv");
                if (!File.Exists(filePath))
                {
                    MessageBox.Show("wareki.csv が見つかりません。", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // CSVファイルを一行ずつ読み込む
                using (StreamReader sr = new StreamReader(filePath))
                {
                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        string[] data = line.Split(',');

                        // 西暦と和暦の2津の情報があることを確認
                        if (data.Length == 2)
                        {
                            // 前後の空白をトリムして辞書に追加
                            warekiMap.Add(data[0].Trim(), data[1].Trim());
                        }
                    }
                }
            }
            catch (IOException ex)
            {
                MessageBox.Show($"ファイルの読み込み中にエラー発生: {ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                // エラーの詳細をコンソールに出力
                Console.WriteLine(ex.ToString());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"予期せぬエラー発生: {ex.Message}", "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Console.WriteLine(ex.ToString());
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // テキストボックス (seirekiInput) から西暦を取得し、
            // warekiMap を使って和暦に変換してラベル (warekiLabel) に表示する
            if (int.TryParse(seirekiInput.Text, out int seireki))
            {
                string seirekiString = seireki.ToString();
                if (warekiMap.ContainsKey(seirekiString))
                {
                    warekiLabel.Text = warekiMap[seirekiString];
                }
                else
                {
                    warekiLabel.Text = "対応する和暦なし";
                }
            }
            else
            {
                warekiLabel.Text = "有効な西暦を入力してください";
            }
        }
    }
}
