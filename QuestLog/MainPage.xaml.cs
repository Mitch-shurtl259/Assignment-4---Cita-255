// =============================================================================
// TODO 1
//
// Add the using line for ObservableCollection, right here at the very top:
////
// Without it you get "The type or namespace name 'ObservableCollection' could
// not be found". Everybody hits this one. It is the easiest thing on the page
// to fix and the easiest thing to forget.
// =============================================================================
using System.Collections.ObjectModel;
using System.Text.Json;

namespace QuestLog;

public partial class MainPage : ContentPage
{
    public ObservableCollection<Quest> Quests { get; } = new ObservableCollection<Quest>();  

    // -------------------------------------------------------------------------
    // TODO 2
    //
    // Right now this is a plain List. A plain List cannot tell anybody it
    // changed -- which is why there is a Refresh() method further down doing
    // the ItemsSource dance by hand.
    //
    // Replace the line below with a PROPERTY holding an ObservableCollection:
    //
    // Three things worth noticing:
    //   * It is a PROPERTY (capital), not a variable. Binding can only see
    //     properties -- that is what last Thursday was about.
    //   * get only, no set. The collection is created once, right here.
    //   * = new() creates it. Never assign a new one later, or the screen stops
    //     watching the one it was given.
    //
    // You will also need to change every "quests" below to "Quests".
    // -------------------------------------------------------------------------


    // The quests the button hands out, in order. Nothing to change here.
   
    int next = 0;

    void Save()
    {
        string path = Path.Combine(FileSystem.AppDataDirectory, "quests.json");
        string json = JsonSerializer.Serialize(Quests);
        File.WriteAllText(path, json);
    }
    void load()
    {
        string path = Path.Combine(FileSystem.AppDataDirectory, "quests.json");
       
        if (!File.Exists(path)) return; // trap 1
             string json = File.ReadAllText(path);
             List<Quest> saved =
             JsonSerializer.Deserialize<List<Quest>>(json);
        foreach (Quest q in saved)
            Quests.Add(q); // trap 2}
    }
    public MainPage()
    {
        InitializeComponent();
        
       

        // ---------------------------------------------------------------------
        // TODO 3
        //
        // Add this line, below InitializeComponent():
        //

        // It means "when the XAML says {Binding something}, look for it on THIS
        // page object." Leave it out and every binding on the page quietly
        // finds nothing -- no error, just an empty list.
        // ---------------------------------------------------------------------
        BindingContext = this;
    }


    // -------------------------------------------------------------------------
    // This whole method exists only because a plain List cannot announce
    // changes. Setting ItemsSource to null and then back is how you force a
    // CollectionView to look again.
    //
    // By the end of the lab this method should not exist.
    // -------------------------------------------------------------------------

    private void UpdateCountLabel()
    {
        CountLabel.Text = Quests.Count.ToString();
    }
    private void OnRemoveClicked(object sender, EventArgs e)
    {
        if (Quests.Count > 0)
            Quests.RemoveAt(Quests.Count - 1);
                
        UpdateCountLabel();
    }

    private void OnAddClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(QuestEntry.Text) ||
         string.IsNullOrWhiteSpace(GiverEntry.Text) ||
         string.IsNullOrWhiteSpace(RewardEntry.Text))
        {
            ErrorLabel.Text = "Error: Please fill in all fields.";
            ErrorLabel.IsVisible = true;
            return;
        }

        // Check that the quest title contains only letters and spaces
        if (!QuestEntry.Text.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
        {
            ErrorLabel.Text = "Error: Quest title can only contain letters and spaces.";
            ErrorLabel.IsVisible = true;
            return;
        }

        // Check that the quest giver contains only letters and spaces
        if (!GiverEntry.Text.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
        {
            ErrorLabel.Text = "Error: Quest giver can only contain letters and spaces.";
            ErrorLabel.IsVisible = true;
            return;
        }

        // Check that reward is a valid whole number
        if (!int.TryParse(RewardEntry.Text, out int reward))
        {
            ErrorLabel.Text = "Error: Reward must be a valid whole number.";
            ErrorLabel.IsVisible = true;
            return;
        }

        // Check that reward is not negative
        if (reward < 0)
        {
            ErrorLabel.Text = "Error: Reward cannot be negative.";
            ErrorLabel.IsVisible = true;
            return;
        }
        Quest q = new Quest
        {
            Title = QuestEntry.Text,
            Giver = GiverEntry.Text,
            Reward = int.Parse(RewardEntry.Text)
        };
        Quests.Add(q);
        next++;

        UpdateCountLabel();

    }
  }
