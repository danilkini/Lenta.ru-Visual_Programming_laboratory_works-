using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Xml;

namespace Lenta.ru
{
    public partial class Form1 : Form
    {
        private List<Article> Articles = new List<Article>();
        private string RssUrl = "http://lenta.ru/rss/articles/";
        private readonly string Separator = new string('-', 40);

        public Form1()
        {
            InitializeComponent();
            listBoxArticles.SelectedIndexChanged += ListBoxArticlesSelectedIndexChanged;
            buttonReadMore.Click += ButtonReadMore_Click;
           
            // ListBox
            listBoxArticles.HorizontalScrollbar = true;
            listBoxArticles.HorizontalExtent = 1000;

            // RichTextBox
            textBoxDescription.ScrollBars = RichTextBoxScrollBars.Both;

            LoadRssFeedAsync();
        }

        private async void LoadRssFeedAsync()
        {
            listBoxArticles.Items.Clear();
            Articles.Clear();

            try
            {
                await Task.Run(() =>
                {
                    XElement rootTag = XElement.Load(RssUrl);
                    var items = rootTag.Descendants("item");

                    foreach (var item in items)
                    {
                        var article = new Article
                        {
                            Title = item.Element("title")?.Value,
                            Link = item.Element("link")?.Value,
                            Description = item.Element("description")?.Value,
                            PubDate = DateTime.TryParse(item.Element("pubDate")?.Value, out DateTime date) ? date : DateTime.MinValue,
                            ImageUrl = item.Element("enclosure") != null ? item.Element("enclosure").Attribute("url")?.Value : null
                        };

                        lock (Articles)
                        {
                            Articles.Add(article);
                        }
                    }
                });

                listBoxArticles.Invoke(new Action(() =>
                {
                    for (int i = 0; i < Articles.Count; i++)
                    {
                        listBoxArticles.Items.Add(Articles[i].Title);
                        if (i < Articles.Count - 1)
                        {
                            listBoxArticles.Items.Add(Separator); // Разделитель
                        }
                    }
                }));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке RSS-ленты: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ListBoxArticlesSelectedIndexChanged(object sender, EventArgs e)
        {
            int index = listBoxArticles.SelectedIndex;
            if (index != -1 && listBoxArticles.Items[index].ToString() != Separator)
            {
                int articleIndex = index / 2;
                var selectedArticle = Articles[articleIndex];

                labelTitle.Text = selectedArticle.Title;
                labelPubDate.Text = selectedArticle.PubDate != DateTime.MinValue ? selectedArticle.PubDate.ToString("f") : "Дата публикации неизвестна";
                textBoxDescription.Text = selectedArticle.Description;
                buttonReadMore.Enabled = !string.IsNullOrEmpty(selectedArticle.Link);

                if (!string.IsNullOrEmpty(selectedArticle.ImageUrl))
                {
                    try
                    {
                        pictureBoxArticle.LoadAsync(selectedArticle.ImageUrl);
                    }
                    catch
                    {
                        pictureBoxArticle.Image = null;
                    }
                }
                else
                {
                    pictureBoxArticle.Image = null;
                }
            }
        }

        private void ButtonReadMore_Click(object sender, EventArgs e)
        {
            int index = listBoxArticles.SelectedIndex;
            int articleIndex = index / 2;
            var selectedArticle = Articles[articleIndex];

            if (!string.IsNullOrEmpty(selectedArticle.Link))
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = selectedArticle.Link,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Не удалось открыть ссылку: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ButtonRefresh_Click(object sender, EventArgs e)
        {
            LoadRssFeedAsync();
        }
        private void panelRss_Paint(object sender, PaintEventArgs e)
        {

        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void listBoxArticles_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        
    }
}
