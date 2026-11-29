# Manual checklist: the desktop app

CI never calls a live mod site, and never clicks through the desktop app, so before each release someone runs these checks by hand against Nexus Mods: once with a **Premium** account and once with a **free** one. Section 15 checks GameBanana, once, without an account and then with a profile linked; section 16 checks mod.io, once, with an API key and then with an access token; section 17 checks DEG Mods, once, without an account; section 24 checks Thunderstore, once, without an account; section 27 checks CurseForge, once, with your own API key. Section 18 checks the games Steam installed on this computer, once, on a computer with Steam and a few games installed. A release is ready when every check passes. The command line has its own checklist, [manual-checklist.md](manual-checklist.md).

The checks download files into a test folder, and keep the library database, settings and credentials apart from your own. One section changes your account: it tracks SMAPI and untracks it again, leaving your tracked mods as they were.

Each check says what to do, then what you should see. Quoted text is what the app shows.

## Before you start

You need:

- the personal API keys of a Premium account and a free account, from [your API keys page](https://next.nexusmods.com/settings/api-keys);
- a browser signed in to Nexus Mods with the **free** account, for section 5;
- PowerShell 7 (`pwsh`), from the repository root.

Section 5 copies the link from the website's button, so it doesn't matter there which app opens `nxm://` links. Section 12 makes ModShelf open them, then gives them back to the app that had them, such as Vortex or Mod Organizer 2.

Set up a folder of its own for the checks, and build:

```powershell
$test = Join-Path ([System.IO.Path]::GetTempPath()) 'ModShelf-desktop-checklist'
$env:ModShelf__DatabasePath = Join-Path $test 'library.db'
$env:ModShelf__SecretsFolder = Join-Path $test 'Secrets'
$env:ModShelf__SecretScope = 'ModShelf.Checklist'
dotnet build
$app = Resolve-Path src/ModShelf.Desktop/bin/Debug/net10.0/ModShelf.Desktop.dll
function app { Start-Process dotnet -ArgumentList "`"$app`"" }
```

The quotes around the path matter: `Start-Process` passes it on as it is, so a path with a space, such as `D:\Repository backups\ModShelf`, would reach `dotnet` as two arguments, and its window would close at once.

Run sections 1 to 14 with the Premium account first, then again with the free account, skipping the checks marked **Premium only** and running those marked **free only**. Run section 15 once, in the Premium run, before section 14. Before the second run, close the app (the tray menu's **Quit ModShelf**), and delete the test folder, so the free account starts afresh:

```powershell
Remove-Item -Recurse -Force $test
```

A new terminal needs the setup lines again. Never paste an API key or an `nxm://` link into a report: both carry keys.

## 1. Start

- [ ] **1.1 The window and the setup.** `app`.
  The main window opens on the Library screen, "The library is empty. Mods you download into it show here, watched for updates.", and over it "Welcome to ModShelf", "Step 1 of 3", "Where your mods go", with the default folder. Its title bar and the taskbar show ModShelf's icon, three books on a shelf.
- [ ] **1.2 Closing the setup.** Close the setup with its window's close button, **Quit ModShelf** from the tray menu, and `app` again.
  The setup is back, at "Step 1 of 3".
- [ ] **1.3 Its pages.** **Choose another folder…**, and pick a new, empty folder named `Library` in the test folder (`$test`). Then **Next**, and **Next** again, and **Back**.
  The folder shown is the one picked, with "The library is in … now." under it. Step 2, "Link your account", has the Nexus Mods card, with what Settings › Accounts shows of it; don't link the account here, section 2 does. Step 3, "Links from websites", says which app opens `nxm://` links, with **Open them with ModShelf**; don't take them here, section 12 does. **Back** returns to step 2.
- [ ] **1.4 Done.** With the Premium account, **Next**, then **Finish**. With the free account, **Skip setup** instead, on any step.
  The setup closes. The Settings screen shows the `Library` folder from 1.3, with **Use the default folder** enabled. `settings.json` in the test folder holds `"setup": { "done": true }`. **Quit ModShelf** from the tray menu and `app` again: the main window opens without the setup.
- [ ] **1.5 The tray icon.** Look in the notification area (on Windows, it may be under the arrow that shows hidden icons).
  ModShelf's icon is there. Hovering over it says "ModShelf". Right-clicking it shows **Open ModShelf**, **Check for updates now** and **Quit ModShelf**.
- [ ] **1.6 One app at a time.** Minimize the window, then run `app` again.
  No second window opens: the first one comes back. The log (section 13) has "ModShelf was launched again, and the launch was handed over to this app".
- [ ] **1.7 The window comes back as it was.** Move the window and make it smaller, collapse the sidebar with the button at its top, open Downloads, and **Quit ModShelf** from the tray menu; run `app`. Then maximize it, quit, and run `app` again, and restore it. With two monitors, leave it on the second one, quit, unplug that monitor (or set Windows to show only the first), and run `app`.
  It opens where and as large as it was, the sidebar collapsed, on Downloads. Maximized, it opens maximized, and restoring it gives the size before. With its monitor gone, it opens whole and centred on the main one, no larger than that screen. `ui-state.json` in the test folder has the window's place, `"menuCollapsed"` and `"screen"`.
- [ ] **1.8 A narrow window.** Make the window about 700 pixels wide, with the sidebar open, and look at the Library, Browse and Downloads screens; then make it wide again.
  Nothing is cut off or squeezed into a narrow column: the Library's **Recent activity** and **Rescan** go under its title and summary; Browse's words box takes the whole row, with **Search**, **Filters** and the view switch under it, and a problem's buttons go under its text; Downloads' link box takes the whole row, with **Download** and **Save to a folder…** under it. Wide again, each is back on one row.
- [ ] **1.9 The database writes ahead.** While the app runs, list the test folder: `Get-ChildItem $test`.
  `library.db-wal` and `library.db-shm` are beside `library.db`. The log (section 13) has "The library database now writes ahead of its file (WAL), so reading it never waits for a change" once, from the first start. After **Quit ModShelf**, both files are gone.

## 2. Link the account

- [ ] **2.1 The row.** Click **Settings** at the bottom of the sidebar.
  The sidebar lists Library, Updates, Browse and Downloads, with **Settings** at its bottom, raised while shown; no account block. Settings opens on **Accounts**, its first category: under "Needs an account", a row for Nexus Mods saying "Not linked", with **Link…** and **Details**; under "No account needed", DEG Mods and Direct link, each saying what ModShelf does there with no account. **Link…** opens the row: "Nexus Mods needs a linked account." with **Link with an API key**; **Less** closes it. On Windows and macOS, no warning about a keyring.
- [ ] **2.2 A wrong key is refused.** **Link with an API key**, type `not-a-real-key`, and **Link**.
  The dialog hides what you type. Then, in the row: "Nexus Mods refused the API key. Check it, then try again."
- [ ] **2.3 The API key page.** **Link with an API key**, then **Open the API key page**.
  Your API keys page opens in the browser. **Cancel** closes the dialog, and the row says nothing new.
- [ ] **2.4 The key links the account.** **Link with an API key**, paste the key, and **Link**.
  "Linked as *your name*." The row shows your picture from Nexus Mods (your initial on a colour until it's read), "Premium" (or "Free") in a tag beside Nexus Mods, and under it your name and what's left of the requests that run out soonest, such as "Kestrel · 498 of 500 requests left this hour", with **Check**. **Details** shows "Linked on *today*", under "API requests left, as Nexus Mods last said:" a line per day and per hour, such as "Per day: 19,999 of 20,000 left, until …", and **Unlink**. With the sidebar's names hidden (the button at its top), Settings shows its icon alone. With the network off, closing and starting the app shows the picture saved.
- [ ] **2.5 Check.** **Check**.
  "Checked at *now*." The requests left went down by one or two.
- [ ] **2.5a Requests running low.** In Settings › Updates, set "Warn about a site's requests for the hour or the day" to **When below 30% are left**, then use the app until fewer than 30% of the hour's requests are left (or set it to a share above what Settings › Accounts shows left), and wait half a minute. Click the strip's ×. Then, on the Updates screen with fewer requests left than the watched mods, **Check now**. Set the warning back to **When below 10% are left (the default)**.
  A strip at the top of the window says "Nexus Mods has *N* of its *M* requests left this hour. They renew at *time*." (or "today", for the day's); × hides it until they renew. **Check now** asks first, "Requests may run out", saying about how many requests the check may take, how many are left and when they renew; **Cancel** checks nothing, **Go on** checks. `settings show` in a terminal says `quota.warnBelow` 30, then 10 (default).
- [ ] **2.6 Linked from the command line.** With the app open on another screen, run `dotnet run --project src/ModShelf.Cli -- account unlink nexus`, then open Settings › Accounts; link it again from the command line (`account link nexus`), and open it again. Link it in the app afterwards if you unlinked it there.
  Settings › Accounts shows the account gone; then linked again, without restarting the app.
- [ ] **2.7 What needs attention.** With the key revoked on Nexus Mods' API keys page (or a key of a free account that's no longer valid), **Check**; then link the key again. Separately, unlink the account, download a file of SMAPI from Browse so it fails for want of an account, and look at the sidebar.
  After the refused check, the row says "Nexus Mods refused the account: link it again." in its problem colour, and **Settings** at the bottom of the sidebar has a badge of 1, its tooltip "Settings: 1 to look at"; linking again clears both. With the download failed for want of an account, the row says "Downloads wait for an account", and the badge counts it until the download is retried or cleared. A newer ModShelf to install counts too (section 10.11).
- [ ] **2.8 The ways in.** From Browse's "Go to Accounts", Downloads' failed download, quick search's "Accounts", and the address `modshelf://accounts`.
  Each opens Settings on **Accounts**.

## 3. Browse

- [ ] **3.1 The games.** Open the Browse screen.
  The game picker's field says "Find a game"; clicking it opens a list under it saying "Type to find any of the *N* games on Nexus Mods, or a game on GameBanana by its name." and which keys do what, once Nexus Mods' games are read, in a few seconds: GameBanana's whole list is never read ([ADR 0088](https://github.com/Valjean15/ModShelf/blob/v1.0.6/docs/adr/0088-games-by-name-and-a-read-only-profile.md)). It starts with no game chosen, whatever the library holds: nothing is listed, and under a globe the screen says "Choose a game to browse its mods". The sidebar's Browse has the globe too, and **Search** above it the magnifier.
- [ ] **3.1a Games by name.** Type each in the game picker: `stalker 2`, `final fantasy 12`, `dragons dogma`, `valley`, `dew`. Then type `star`, press ↓ twice and Enter; open it again, type `sky`, and press Escape.
  S.T.A.L.K.E.R. 2: Heart of Chornobyl; Final Fantasy XII: The Zodiac Age; Dragon's Dogma 2; for `valley`, the games whose names start with "Valley" first, then Stardew Valley and the others; for `dew`, "No game's name has “dew”." Clearing the field shows the hint again. ↓ moves the highlight, and Enter chooses the third game: it shows as a chip in the field, and its rows load. Escape closes the list, forgetting `sky`, the chip still there. Each game's name has its site after it, as in "Stardew Valley (Nexus Mods)", since GameBanana's games are found too, by a word of 3 letters or more, "Finding games on GameBanana…" while it's asked; a game on both shows twice. For `dew`, a GameBanana game's name may hold it: write down which.
- [ ] **3.1b The site box.** Open the box left of the game picker, choose **Nexus Mods**, and type `persona` in the game picker; choose **GameBanana**, and type `persona` again; choose **All sites**. Then choose **GameBanana** again, quit the app (**Quit ModShelf**), start it, and open Browse.
  The box lists **All sites**, DEG Mods, GameBanana, mod.io and Nexus Mods. With Nexus Mods, the picker lists only Nexus Mods' games, without "(Nexus Mods)" after their names, and its hint names Nexus Mods alone; nothing is asked of GameBanana. With GameBanana, its Persona games, found by name; the game chosen before, of Nexus Mods, gives way to the GameBanana game the library has the most mods of, or, with none, the picker opens for one. **All sites** brings every site's games back, each with its site. After the restart the box says GameBanana, and Browse starts on the GameBanana game chosen last. Quick search (Ctrl+K) opening a Nexus Mods game puts the box on Nexus Mods.
- [ ] **3.2 Search.** Choose Stardew Valley (type to filter the list), type `smapi` in the search box, and **Search**.
  "*N* mods match." SMAPI is near the top, with its downloads, endorsements and last update.
- [ ] **3.2a The game's rows.** Clear the search box.
  The results give way to three rows: **Trending**, **Recently added** (each card says "Added *when*") and **Recently updated** ("Updated *when*"), each scrolling sideways, Trending's mods the ones the website's Stardew Valley page calls trending. **Show all** beside Recently added lists every mod, newest first, and the results say "Order: Newest"; clearing the search box again brings the rows back without them loading again. With **Rows** in the view switch beside **Filters** (its tooltips name the views), the rows' cards have no pictures.
- [ ] **3.2b The game chosen last, and its ×.** Quit the app (**Quit ModShelf**), start it, and open Browse. Then click the × on Stardew Valley's chip. Quit, start it again, and open Browse.
  After the first restart, Browse opens on Stardew Valley as soon as Nexus Mods lists it, even while other sites' games are still read, and `ui-state.json` has `"browseGame": "nexus/stardewvalley"`. The × takes the chip away without opening the list: nothing is listed, the screen asks for a game again, **Tracked mods** goes, and `browseGame` leaves `ui-state.json`. After the second restart, Browse starts with no game.
- [ ] **3.3 Order and pages.** **Filters**, choose **Newest** in the order box, and **Apply**. Then **Load more** at the bottom.
  The card opens over the results on the right, and the keyboard is in it. Choosing in it searches nothing; **Apply** closes it, and the list starts over, newest first, saying "Order: Newest". **Load more** adds the next mods below.
- [ ] **3.3a Size, name and unique downloads.** In **Filters**, apply **Largest**, then **Name, A to Z**, then **Most unique downloads**.
  Largest: each mod says its size, the biggest first (several GB at the top). Name, A to Z: names starting with quotes and digits first, then A. Most unique downloads: SMAPI and Content Patcher near the top.
- [ ] **3.3a2 Endorsements.** In **Filters**, open the order box, then apply **Most endorsements**, then **Fewest endorsements**.
  It lists 14 orders. Most endorsements: SMAPI and Content Patcher near the top, each mod saying its endorsements. Fewest endorsements: mods with few or none first.
- [ ] **3.3b Time window, category and page size.** In **Filters**, choose **Week** under "Updated within", **Modding Tools** in the category box and **50** under "Per page", then **Apply**.
  One search: every mod listed was updated in the last week (open one to see its last update), only Modding Tools, 50 mods before **Load more**, which keeps all three. Under the search, chips say "Updated in the last week" and "Category: Modding Tools", and the button says "Filters · 2"; the page size has no chip.
- [ ] **3.3c Chips, Close and Reset.** Click the × of "Category: Modding Tools". Then open **Filters**, choose another category, and press Escape; open it again, choose another category, and **Close**. Open it again, **Reset**, and **Apply**. Then apply **Week** under "Updated within" again, and **Clear all**.
  The × searches again at once, without the category, and the chip goes ("Filters · 1"). Escape and **Close** close the card without searching, and it opens again on what's applied. **Reset** puts the card back to the order Browse starts on, any time, all categories, no author, adult content left out and 20 per page (or Stardew Valley's own Browse settings, when it has some), searching only on **Apply**. **Clear all** removes every chip, keeping the order and page size, in one search.
- [ ] **3.3d Each game keeps its own.** Apply **Modding Tools** for Stardew Valley, choose another game, then Stardew Valley again.
  The other game starts on every category, with its own. Back on Stardew Valley, its rows show, and **Filters** and the chip still say Modding Tools; searching uses it. After a restart, it starts afresh.
- [ ] **3.4 Author.** In **Filters**, type `Pathoschild` in the author box, and press Enter.
  Only Pathoschild's mods, with the chip "Author: Pathoschild".
- [ ] **3.5 A mod's page.** Click the × of the author chip, search `smapi`, and click SMAPI.
  Its square picture beside its name (large with **Cards**), its name, then "by Pathoschild", "Modding Tools", its version, endorsements, downloads and last update, and its summary. **Open on Nexus Mods**, **Watch** and **Track on Nexus Mods** (Premium). "Files on Nexus Mods" lists its main file with **Download** and **Save to a folder…**; **Show *N* more files: old versions, …** lists the old versions. Beside them (below them in a narrow window), "Changelog" shows the latest three versions, newest first, with **All *N* entries** for the rest, and "Details" says "Mod ID 2400" and "Category Modding Tools".
  **Back to the list** has an arrow before it. With the page open, switch the view switch to **Rows**, **Thumbnails** and **Cards**: the picture goes with **Rows**, comes back small with **Thumbnails** and large with **Cards**, each time without leaving a blank square. Alt+Left goes back to the list, and so does the mouse's back button; click SMAPI again.
- [ ] **3.6 A link in the search box.** **Back to the list**, paste `https://www.nexusmods.com/stardewvalley/mods/2400` into the search box, and **Search**.
  SMAPI's page opens.
- [ ] **3.7 Links it refuses.** Paste each, and **Search**:
  - `https://www.nexusmods.com/stardewvalley/mods/999999999`: "The site has no such mod."
  - `https://example.com/file.zip`: "No site ModShelf knows has mods at that link."
- [ ] **3.8 Previews.** **Back to the list**, search `smapi` again, and look at the results with each of **Cards**, **Thumbnails** and **Rows** in the view switch beside **Filters**.
  Each view's icon names it in a tooltip. **Cards**, the default: each mod is a card with its picture across the top, as many side by side as fit; clicking one opens it. **Thumbnails**: the list, with each mod's thumbnail beside it. **Rows**: the list without pictures. A mod without a picture shows a faint picture sign. The choice stays after closing and starting the app.
  Then switch quickly between the three, a few times, straight after a search, while pictures are still coming: every picture shows once it's read, with none left blank.
- [ ] **3.8b Small pictures.** Choose GameBanana's Friday Night Funkin' and **Search**, with **Cards**; open a mod whose card picture looks small.
  A picture too small for its card shows sharp, at about its own size, in the middle of the card, over a blurred, slightly darker copy of itself that fills the card; a large picture fills its card as before. On the mod's page, the same in its square. Adult pictures (3.9) are blurred all over, with no sharp copy.
- [ ] **3.8a Many cards.** With **Cards**, choose GameBanana's Friday Night Funkin' and **Search**, then **Load more** nine times (200 mods). Scroll to the end and back; narrow the window, then widen it; click the search box and press Tab until a card has the focus, then keep pressing Tab. Then, in the Library with its previews on **Cards** (Settings › General › Previews), open the game with the most mods, scroll halfway, and change **Sort**.
  Each **Load more** adds its cards at once, and the screen scrolls without stopping, every card drawn when it comes into view. Each row holds as many cards as fit, counted again as the window narrows or widens; the last row's cards are as wide as the others. Tab goes from card to card (each card, then its box), the list scrolling to show each. In the Library, the game's mods show at once, and sorting them again redraws the cards shown at once.
- [ ] **3.9 Adult pictures.** Choose Skyrim Special Edition, tick **Include adult content** in **Filters** and **Apply**, and search `outfit`.
  A chip says "Adult content included". The adult mods' pictures are blurred, and their cards say "Adult · blurred". No sharp adult picture shows, even for a moment.
- [ ] **3.10 Select mods.** Choose Stardew Valley, search `smapi`, and tick the boxes of two mods (at the top left of each card; with **Rows**, beside each name).
  "2 selected", with **Download selected (2)** and **Clear selection**, and **Select all shown** is half ticked. Clicking a box doesn't open its mod. Ticking **Select all shown** selects every mod listed; **Load more** keeps them, and **Select all shown** is half ticked again. **Clear selection** clears them all, and a new search starts with none selected. Don't download them here: 9.7 does.

## 4. Download into the library (Premium only)

- [ ] **4.1 From a mod's page.** On SMAPI's page, **Download** on its main file.
  A note says where it downloads, and that it shows on the Downloads screen. The Downloads screen shows it with its progress, speed and time left, then "Done", after a green tick, with its bar green. A failed download, such as 2.7's, shows a warning sign before why, and its bar orange.
- [ ] **4.2 In the library.** Open the Library screen.
  "1 game · 1 mod · *size* on disk" under the heading. Stardew Valley's row: a cover with its banner from Nexus Mods ("S" on a colour for a moment, until it arrives), "1 mod", "Up to date", the file's size, and in "Checked" when it was last checked for updates, or "Not yet". Click it: "Library › Stardew Valley", its cover and "1 mod · Up to date · *size* on disk" at the top, then SMAPI's row: its name, "by Pathoschild", your version (the file's), no status, "1 file", the size, and when Nexus Mods last updated it. In its **…** menu, **Open folder** opens SMAPI's folder, `Library\nexus\stardewvalley\<SMAPI's name> (2400)` in the test folder, holding the file. **Open on its site** opens the mod's page in the browser.
- [ ] **4.3 Again.** On the Downloads screen, paste SMAPI's link (`https://www.nexusmods.com/stardewvalley/mods/2400`) and **Download**.
  "… is in the library already." Nothing new downloads.
- [ ] **4.4 An old version.** On SMAPI's page in Browse, **Show … more files**, then **Download** on an old version.
  It downloads into SMAPI's folder too. The Library shows SMAPI with 2 files.
- [ ] **4.5 Delete a file.** Open SMAPI's page from the Library screen. In "Your files", open the old version's **…** menu, and **Delete…**.
  "Delete this file?", with its name and size. **Cancel** leaves it. **Delete…** again, then **Delete**: the file is gone from SMAPI's folder and from "Your files", and back in Stardew Valley's mods, SMAPI shows "1 file".
- [ ] **4.6 Pictures in the library.** On the Library screen, look at the games, then Stardew Valley's mods, with the Library's previews (Settings › General › Previews) on **Thumbnails**, the default, then **Cards**.
  The games: a small cover in each row, Stardew Valley's banner from Nexus Mods; then cards with it large, each with its name, mods, size and updates; with **Rows**, rows without covers. The mods: a thumbnail of SMAPI's picture beside its name; then a card with the picture, its name, its **…** menu, "by Pathoschild", its version, "1 file" and size. The test folder now has a `pictures` folder, beside `library.db`, with files named by long hexadecimal names. With the network off, closing and starting the app shows the same pictures of mods, and the games' initials on their colours, since Nexus Mods can't say where their banners are.
- [ ] **4.7 A library mod's page.** Click SMAPI's name on the Library screen (or **Open** in its **…** menu).
  The page opens in place of the list, under "Library › Stardew Valley › SMAPI". "Your files": SMAPI's folder, then the file with "Main", its name, size, "Downloaded *today*" and its SHA-256 shortened to its ends; the copy button beside it puts the whole SHA-256 on the clipboard. **Open folder** opens SMAPI's folder. In "Files on Nexus Mods", the downloaded file says "In the library" instead of **Download**. "Details" adds "In the library since *today*" and "Last checked". **Rescan** and **Remove from library** are under the name. **Stardew Valley** in the line at the top goes back to its mods, and **Library** to the games; the arrow before them, Alt+Left and the mouse's back button go back one step, to Stardew Valley's mods.
- [ ] **4.8 A file missing from disk.** Rename SMAPI's file in its folder, then open SMAPI's page again.
  The file says "Missing from disk". Name it back, **Rescan** on the page: "Rescan finished", and the file no longer says so.
- [ ] **4.9 Offline.** Turn the network off, open the Library screen's SMAPI again.
  A strip says "Nexus Mods couldn't give the mod, so its saved details show: …", with **Try again**. The page shows SMAPI's saved name and picture, and your files; "Files on Nexus Mods" and "Changelog" say "Shown once Nexus Mods gives the mod." Turn the network on and **Try again**: the strip goes, and the whole page shows.
- [ ] **4.10 Recent activity.** On the Library screen's games, **Recent activity**.
  "Library › Recent activity", then today's heading "Today", with, newest first: the old version deleted in 4.5, "Deleted … from disk and the library."; the old version downloaded in 4.4; and SMAPI downloaded in 4.1, each with its time, a tag (Downloaded, Deleted), SMAPI's name and "Stardew Valley". **Show** **Deleted files** leaves the deletion alone; **Removed mods**: "Nothing of that kind happened in the last year."; **Everything** again. Click SMAPI's name: its page opens under "Library › Recent activity › SMAPI", and **Recent activity** goes back to the list. **Library** goes back to the games. A library from before 0.9.3 starts its activity with what happens after the update.

## 5. Download through the website (free only)

- [ ] **5.1 It waits for you.** On SMAPI's page in Browse, **Download** on its main file. Open the Downloads screen.
  The download says "Waiting for you: start the download on Nexus Mods, then paste the link it hands over", with **Open on Nexus Mods**, **Paste link…** and **Choose the file…**. Above the list, "1 file waits for you on Nexus Mods. …" with **Open the next page**; the line under the heading says "1 waiting for you", and the "Waiting for you" tab counts 1. The Downloads screen's badge counts 1.
- [ ] **5.2 The page.** **Open on Nexus Mods**, then **Open the next page**.
  Each opens the file's page on the Files tab.
- [ ] **5.3 Not a link.** **Paste link…**, type `hello`, and **Continue**.
  "That isn't a link. Copy the link the download button on Nexus Mods holds, and paste that."
- [ ] **5.4 The link.** On the website, start the file's download with the download for mod managers (on the "Slow download" page, the button's link). Copy the `nxm://` link it holds (right-click, copy link), then **Paste link…**, paste it, and **Continue**.
  The download starts, and ends "Done". The badge goes. The Library shows SMAPI with its file.
- [ ] **5.5 Another file's link.** Start an old version of SMAPI's download from its page in Browse, then paste the `nxm://` link of a different file into its **Paste link…**.
  "That link is to another file, *…*. Paste the link for *…*."
- [ ] **5.6 The link in the box.** Paste the right file's `nxm://` link into the Downloads screen's own link box, and **Download**.
  The waiting download goes on, and ends "Done".
- [ ] **5.7 The file's page isn't the link handed over.** Start another old version of SMAPI's download from its page in Browse. On the Downloads screen, **Open on Nexus Mods**, copy the page's address from the browser's address bar, then **Paste link…**, paste it, and **Continue**.
  "That's a link to *the file's name*, but not the one Nexus Mods hands over. Start the download on its page, then paste the link its download button holds." **Cancel** the download.
- [ ] **5.8 The file from the browser.** Start another old version of SMAPI's download from its page in Browse. On the website, download it with **Manual download** on the "Slow download" page, into the browser's usual Downloads folder.
  A few seconds after the browser finishes, the download ends "Done", without a link pasted: the file has left the Downloads folder for SMAPI's folder in the library. The log has "The browser saved *the file's name*, for download job …: Taken", and no path.

## 6. Save to a folder

- [ ] **6.1 A folder of your own.** On the Downloads screen, paste SMAPI's link, and **Save to a folder…**. Pick a new folder in the test folder. On the free account, start it on the website and paste the link as in 5.4.
  "Downloading … into …", then "Done". The file is in the folder you picked, and the Library doesn't list it.
- [ ] **6.2 Again.** The same link, **Save to a folder…**, and the same folder.
  "… is saved in … already." Nothing new downloads.

## 7. Pause, resume and cancel

Use a file of a few hundred MB: for example a texture pack's main file. Copy its link from the mod's Files tab.

- [ ] **7.1 Pause.** Paste the link on the Downloads screen and **Download** (on the free account, start it on the website and paste the link). At about a third, **Pause**.
  "Paused". The mod's folder in the library holds a `.part` file.
- [ ] **7.2 Resume.** **Resume** (on the free account, it may wait for a new link: start it again on the website, and paste it).
  It goes on from about a third, not from zero, and ends "Done".
- [ ] **7.3 Quit halfway** (Premium only). Start another large file, and at about half, **Quit ModShelf** from the tray menu. Then `app`.
  The download goes on from where it was, and ends "Done".
- [ ] **7.4 Cancel.** Start another large file, and **Cancel** halfway.
  "Stop this download for good?" **Stop and delete**: "Cancelled", and the `.part` file is gone. **Clear finished** takes the done and cancelled downloads off the list; their files stay.
- [ ] **7.5 The summary and tabs.** Start a large file and **Pause** it; start another and let it run.
  The line under the heading says "1 downloading at *speed*, 1 paused", then "1 paused" once the second is done. "Under way" counts and shows the paused one, "Finished" the done ones, and "Failed" says "No downloads here." when none failed. **All** shows every download again. Cancel the paused one.
- [ ] **7.6 A speed limit.** In Settings › Library › "Download speed", tick **Limit downloads to** with **1** and **MB/s**. Start a large file on the Downloads screen. Halfway, flick the switch under the heading off, then on. Then in Settings, choose **KB/s**, and press the box's up arrow once. Last, untick the box.
  The settings file holds `"downloads": { "speedLimit": "1MB" }`. The Downloads screen says "Limited to 1.00 MB/s" with the switch on, and the download's speed stays near 1 MB/s; switched off, "Not limited (1.00 MB/s when on)", the file holds `"speedLimitOn": false`, and within a couple of seconds the speed is the connection's; on again, it's back near 1 MB/s. **KB/s** shows 1024, and the arrow 1088, saved as `"1088KB"`. Unticked, the Downloads screen says "Not limited (1.06 MB/s when on)". `ms settings reset downloads.speedLimit` takes the line off the Downloads screen the next time it shows.

## 8. Updates

An update needs a mod whose newest file the library doesn't have. Content Patcher's old versions lead to its newest main file.

- [ ] **8.1 An old version.** In Browse, paste `https://www.nexusmods.com/stardewvalley/mods/1915` into the search box and **Search**. **Show … more files**, then **Download** on one of the newest old versions. On the free account, start it on the website and paste the link as in 5.4.
  The Library lists Content Patcher, watched, with that file.
- [ ] **8.2 Check now.** Open the Updates screen, and **Check now**.
  "Checked *N* mods with *N* requests. 1 new update." The line under the heading says "1 update for 1 mod · checked just now, next in 6 hours" (the default interval). Under "Stardew Valley", with its icon from Nexus Mods, "1 update" and **Update all (1)**: Content Patcher, its change of version in a blue tag ("*old* → *new*"), its file's name, "Uploaded …", and "Replaces …" the old version. The Updates screen's badge counts 1.
- [ ] **8.2a The update on the mod's page.** Open Content Patcher's page from the Library screen.
  In "Files on Nexus Mods", its newest main file says "Update for your *version*" in a tag, and its **Download** is the blue one.
- [ ] **8.2b What it needs.** "Requirements" on Content Patcher's page.
  "SMAPI - Stardew Modding API", "In library" (from 4.1), and **Open**, which opens SMAPI's page in its place, from the top. Under the list: installing them is up to your mod manager. SMAPI's own page has no "Requirements".
- [ ] **8.2c A game's mods.** On the Library screen, open Stardew Valley.
  Content Patcher says "Update to *version*" in a blue tag, and the heading counts "1 update", with **Update all (1)** beside **Rescan**. "Has an update 1" shows Content Patcher alone; with "Watched" on too, still it; both off, both mods. Rename SMAPI's file in its folder, then go back to the games and open Stardew Valley again: "Missing files 1", and SMAPI says "1 file missing" in an orange tag (name the file back, and open the game again). "pathos" in the filter finds Pathoschild's mods by author. "Sort" by **Updates first**, **Updated on site**, **Size** and **Added to library** reorders them, and **Name** puts them back. With the window narrow, each mod's version, files and size go under its author, and the "Your version", "Files", "Size" and "Updated on site" columns go.
- [ ] **8.2d Select mods.** In Stardew Valley's mods, tick SMAPI's box, then Content Patcher's.
  "1 selected" with **Update selected (0)** greyed out, then "2 selected" with **Update selected (1)**, and **Select all shown** goes from half ticked to ticked. "content" in the filter hides SMAPI and unselects it: "1 selected". Clear the filter; **Select all shown** selects both, and **Clear selection** neither. With **Cards**, each card has its box at the top left, and clicking it doesn't open the mod. Don't update them here: 8.4 does.
- [ ] **8.2e Watch, unwatch and remove the selection.** Select SMAPI and Content Patcher, and **Unwatch (2)**; **Undo** on the bar at the bottom. Select both again, **Remove (2)**, then **Undo**. Select one, unwatch it from its **…** menu, then select both and **Watch (1)**.
  Beside **Update selected**, the buttons count what they'd change: **Watch (0)** greyed out and **Unwatch (2)** while both are watched, **Remove (2)**. Unwatching says "2 mods are no longer watched." with **Undo**, which watches both again; removing says "2 mods removed from the library; their files stay in their folders.", the game's list empties, and **Undo** brings both back as they were, their files where they were. **Watch (1)** watches only the unwatched one, offering no undo. Each time, the mods done are unselected. Nothing is asked of Nexus Mods (the log has no request).
- [ ] **8.3 Changes.** Look under the update, without clicking anything.
  "What changed in *version*" and its entry in Content Patcher's changelog, or "The changelog says nothing about this version." Going to another screen and back doesn't read it again (the log has no new request).
- [ ] **8.3a Pin, skip and a note.** On the Library screen, open Stardew Valley, and in Content Patcher's **…** menu, **Pin at this version**.
  Its status says "Pinned at *version*", the heading says "Up to date" without **Update all**, and the Updates screen lists nothing, its badge gone. In the menu, **Add a note…**: type two lines (Enter starts the second) and **Save**. Content Patcher's page shows "Pinned at *version*: its updates aren't offered." and the note above "Your files", and its newest main file no longer says "Update for your …". The menu's **Edit the note…** starts with it; emptied and saved, it's gone. **Unpin**: the update is back. On the Updates screen, **Skip** on it: it leaves, and Content Patcher's status says "1 update skipped"; **Offer skipped updates again** in its menu brings it back. While it's pinned, `library list` in a terminal says "yes, pinned", and lists the note under "Notes:".
- [ ] **8.3b Undo.** In Content Patcher's **…** menu, **Pin at this version**, then **Undo** on the bar at the bottom. **Unwatch** it, and wait. **Watch** it again. On the Updates screen, **Skip** its update, then **Undo**. Add a note to it and save, then empty the note and save.
  After pinning, a bar at the bottom of the screen says "Content Patcher pinned." with **Undo**; **Undo** closes it, and Content Patcher is unpinned, its update offered again. After **Unwatch**, "Content Patcher is no longer watched.", and the bar goes by itself after about ten seconds, leaving it unwatched; watching it again shows no bar. After **Skip**, "Content Patcher: update *version* skipped."; **Undo** brings the update back to the Updates screen, not skipped. Saving a note shows no bar; emptying it says "Note removed from Content Patcher.", and **Undo** brings the note back. The bar's × closes it, and a newer change takes its place.
- [ ] **8.4 Download the update.** **Update all (1)** at the top of the Updates screen.
  "Downloading into …", Content Patcher's folder, under the update. On the free account, the Downloads screen says "1 file waits for you on Nexus Mods. …": **Open the next page** opens the file's page; start it there and paste the link as in 5.4. Once done, the update leaves the list and the badge goes. The Library's Content Patcher has both files: the default rule keeps the newest 2 versions.

## 9. Watch and track

- [ ] **9.1 Unwatch.** On the Library screen, in Stardew Valley's mods, open SMAPI's **…** menu, and **Unwatch**.
  SMAPI says "Not watched"; "Watched" counts one fewer. **Check now** on the Updates screen counts one mod fewer.
- [ ] **9.2 Watch from Browse.** Open a mod of another game you haven't downloaded in Browse, such as SkyUI for Skyrim Special Edition, and **Watch**.
  "Watched for updates, in the library." The Library lists its game, and among the game's mods, it says "Watched only" and "No files".
- [ ] **9.2a The games.** On the Library screen, with the games shown.
  The heading counts 2 games. "Sort" by **Most mods** (the default), **Name**, **Most space** and **Updates first** reorders them; games that tie go by name. "stardew" in the filter leaves Stardew Valley; "zzz" says "No game's name has “zzz”." With the window narrow, each game's mods and updates go under its name, "Checked" goes, and the sort goes below the filter.
- [ ] **9.2b One site.** Look at the Library's games, an open game and its **Recent activity**, the Updates screen's games, the Downloads screen's rows, the games in Settings › Games, and a mod's page from the Library and from Browse.
  None says "Nexus Mods" beside its name, and the Library has no "Site" box: Nexus Mods is the only site in use, and direct links aren't a site. In Settings › Games, games go by their names alone.
- [ ] **9.2c The game picker.** In Browse, click the game picker, then one of the recent searches. Close the app and start it again, and click the game picker.
  "Your games" lists the library's games, the one with the most mods first, each saying "*N* mods in your library", with its cover; typing `s` lists the other games whose names have it under "Other games on Nexus Mods", "Not in your library". "Recent searches" shows the words searched in Browse so far, the newest first (`outfit`, `smapi`, …); clicking one searches it in the chosen game. After the restart they're still there. **Clear** beside "Recent searches" forgets them at once; after another restart they're still gone, and `ui-state.json` has no `"browseSearches"`.
- [ ] **9.2d Quick search.** On the Downloads screen, press Ctrl+K (⌘K on macOS), then Escape; click **Search** at the top of the sidebar. Type `stardew`, press ↓ and ↑, and Enter. Press Ctrl+K and type `smapi`, and Enter; again with `skyrim`, choosing the Skyrim Special Edition game; again with `folder`, and Enter; again with `updates`, and Enter. Press Ctrl+K once more, and click the first recent search. Collapse the sidebar and hover over its search icon.
  A box opens over the screen, the screen dimmed, with the cursor in its field: with nothing typed, the recent searches, then the screens. Escape closes it, and the keyboard is back where it was. `stardew` lists Stardew Valley under "Games", "In your library · *N* mods", with its cover, saying **Open in the Library** while highlighted; ↓ and ↑ move the highlight; Enter opens the Library at Stardew Valley's mods. `smapi` lists SMAPI under "Mods in your library", opening its page. Skyrim Special Edition, which the library no longer has after 9.5, says "On Nexus Mods" and opens Browse on it. `folder` lists settings such as "Library › Library folder", opening that category. `updates` lists the Updates screen. The recent searches are those that opened something, the newest first, and clicking one searches it again. The collapsed sidebar's icon says "Quick search (Ctrl+K)". `ui-state.json` has `"quickSearches"`. **Clear** beside "Recent searches" forgets them, the cursor staying in the field, and `"quickSearches"` leaves `ui-state.json`.
- [ ] **9.3 Track** (Premium only). On SMAPI's page in Browse, **Track on Nexus Mods**.
  "Tracked on Nexus Mods." **Tracked mods** for Stardew Valley lists SMAPI under "*N* tracked mods of Stardew Valley on Nexus Mods.", and the website's Tracking Centre shows it.
- [ ] **9.4 Untrack** (Premium only). **Untrack on Nexus Mods**.
  "No longer tracked on Nexus Mods." It's gone from **Tracked mods** and from the website. If SMAPI was tracked before you started, track it again.
- [ ] **9.5 Remove from the library.** On the Library screen, open the **…** menu of the mod you watched in 9.2, and **Remove from library**; then **Undo** on the bar at the bottom. **Remove from library** again, and let the bar go.
  Nothing asks first: the mod leaves the Library, and so does its game, which had no other mod, and a bar at the bottom says "*name* removed from the library; its files stay in its folder." with **Undo**. **Undo** brings the mod and its game back, watched as before. The second time, the bar goes by itself after about ten seconds; **Check now** on the Updates screen counts one mod fewer. Removing a mod with files leaves them in its folder.
- [ ] **9.6 Rescan.** Copy a file of SMAPI's from its page on Nexus Mods (**Manual download**) into SMAPI's folder, then **Rescan** at the top of the Library screen.
  "Rescan finished", saying a file found on disk was added; SMAPI shows one file more, with its SHA-256. **Rescan** in SMAPI's **…** menu right after says "Nothing new".
- [ ] **9.7 Download selected.** In Browse, choose Skyrim Special Edition, search `skyui`, select the first two mods, and **Download selected (2)**.
  "Queued 2 files. They show on the Downloads screen.", and the boxes clear; a mod without a main file says instead that it couldn't be queued, and why. The Downloads screen downloads each one's newest main file into its folder in the library (on the free account, both wait for you: start them as in 5.4, or cancel them). Once they're done, select the same two again and **Download selected (2)**: "Their files are in the library already."

## 10. Settings

- [ ] **10.0 Categories and search.** Open Settings, then each category in its list.
  It opens on **Accounts** (section 2). **General**: the theme, closing the window, the previews, and pictures and mod details. **Library**: the library folder, your browser's downloads, the folder pattern, old versions, the download speed and **Rescan the library**. **Updates**, **Links**, **Agents** (AI agents, connecting them and their address; [manual-checklist-mcp.md](manual-checklist-mcp.md) section 0 checks them), **Games** (each game's own settings, the library's games each with its banner from Nexus Mods) and **About** show theirs. Type `folder` in **Search settings**: the library folder, your browser's downloads, the folder pattern, old versions (the _archive folder), the rescan, the games' patterns and About (the log folder), under "Settings that match “folder”", and Accounts, General, Updates and Links fade in the list; `api key` finds the accounts. `zzz`: "No setting matches “zzz”." Type `stardew`: **Games** shows Stardew Valley alone, its page open. Escape, or choosing a category, ends the search. **Rescan the library** says what it found, as on the Library screen. Make the window narrow: the categories move above the settings, side by side.
- [ ] **10.1 Folder patterns.** In **Library**, under "Folder pattern", change every game's pattern to `{source}/{game}/{modid}/{file}`.
  The example under it changes as you type. `{mod}/{file}x` says what's wrong, and **Save** is disabled. With the right pattern, **Save**: a mod the library doesn't have yet then downloads to `nexus\<game>\<mod's ID>\…`. Mods in the library keep their folders, and files downloaded already stay where they are.
- [ ] **10.1a Each screen's previews.** In **General**, under "Previews", choose **Cards** for the Library, **Rows** for Browse and **Thumbnails** for Updates and Downloads, then look at each screen. Choose **Cards** in Browse's view switch, and come back. Then set them back: **Thumbnails**, **Cards**, **Rows**, **Rows**.
  Four rows: the Library ("Its games, a game's mods and a mod's page") and Browse with **Rows**, **Thumbnails** and **Cards**, Updates and Downloads without **Cards**. Each choice is kept at once, the settings file's `"previews"` holding those that aren't the default. The Library shows its games and mods as cards; Browse its results as rows, its view switch on **Rows**; Updates and Downloads their thumbnails. No screen but Browse has a previews control. Browse's **Cards** shows in Settings when it's shown again.
- [ ] **10.2 A game's own settings.** In **Games**, **Add a game…**, type `stardewvalley` and press Enter. On its page, **Override** each setting in turn: under "Folder pattern" change its pattern and **Save**; under "Old versions" choose the _archive folder; under "Update checks" choose **Every day**; under "Notices" untick the box; under "Previews" choose **Cards**; under "Browse" choose **Recently updated**, **Updated in the last week** and **50 per page**. Then **Use default** for each.
  Every setting says **Uses default** and what every game's is, until **Override** shows it, set as every game's, with **Overridden**. The pattern's example shows the game. The game's row counts the settings overridden, and the settings file holds each under `"games": { "stardewvalley": … }`. Each **Use default** takes it out; with none left, the row says "Uses the defaults" and the file holds no `games`.
- [ ] **10.2a Browse as a game says.** Override stardewvalley's Browse as in 10.2, then choose Stardew Valley on the Browse screen, and **Search**.
  The toolbar starts on **Recently updated**, **Updated in the last week** and **50 per page**, and the search lists 50 mods updated in the last week, the most recent first. Choosing another game without its own leaves the toolbar as it is.
- [ ] **10.2b Hidden games.** On stardewvalley's page, tick "Hide Stardew Valley in the Library, Updates and Browse". Then look at the Library, Updates and Browse screens, and tick **Show hidden games (1)** on the Library's games. Untick the hide box afterwards.
  The row says "Hidden". The Library's games leave Stardew Valley out until **Show hidden games (1)** is on; Updates leaves out its updates, and its badge doesn't count them; Browse's game box doesn't offer it. Its mods are still checked by **Check now**. Unticked, it's everywhere again.
- [ ] **10.2c A game's gear.** On the Library screen, open a game, then click the gear beside its name.
  The Settings screen opens on **Games**, at that game's page.
- [ ] **10.2d A game's previews.** With the Library's previews on **Thumbnails**, override Stardew Valley's previews and choose **Rows**. Open Stardew Valley on the Library screen, then another game; then choose Stardew Valley on the Browse screen and **Search**. Choose **Cards** in Browse's view switch, go back to Settings, then **Use default** on its previews.
  Stardew Valley's page shows its mods without pictures; the other game shows thumbnails. Browse shows Stardew Valley's results without pictures too, its view switch on **Rows**, with a tooltip saying a choice changes the game's, while another game shows cards. After **Cards** in Browse, Settings shows Stardew Valley's previews on **Cards**, and General › Previews still says **Thumbnails** for the Library and **Cards** for Browse. **Use default** brings back the screens' previews on both.
- [ ] **10.2e A change from the command line.** With the app open on another screen, run `dotnet run --project src/ModShelf.Cli -- settings set games.stardewvalley.notify false`, then open the Settings screen at Stardew Valley's page.
  "Notices" says **Overridden**, with the box unticked, without restarting the app.
- [ ] **10.2f A game's own folder.** With Stardew Valley's files in the library, run `dotnet run --project src/ModShelf.Cli -- library move-game stardewvalley "<a new folder>" --yes`, then look at Stardew Valley in the Library, its SMAPI page, and its page in Settings › Games. Move it back with `library move-game stardewvalley --yes` afterwards.
  No file of Stardew Valley says it's missing; **Open folder** on SMAPI opens its folder under the new folder; the folder pattern's example on Stardew Valley's Settings page starts with the new folder. **Choose another folder…** for the library moves only the other games' files, and refuses a folder that holds Stardew Valley's.
- [ ] **10.2g Add a game by its name.** In **Games**, **Add a game…**, type `starf`, and click Starfield.
  The dialog lists Nexus Mods' games but those listed already, "Type to find any of the *N* games on Nexus Mods." until you type; Starfield is added, chosen, and "Uses the defaults". Typing a key no game has, such as `notagame`, and **Add** adds it by its key.
- [ ] **10.2h A game's folder in Settings.** On Stardew Valley's page in **Games**, with its files in the library, look at "Folder", then **Choose…** a new empty folder, and **Move**. Then **Move back to the library**, and **Stop** while it moves, if it's slow enough to. Then, with a download of Stardew Valley paused on the Downloads screen, **Choose…** again. With a drive that's nearly full, such as a small USB stick, choose a folder on it.
  "Folder" says **Uses the library**, "Its *N* mods' files, *size*, are in the library's folder.", and the library's folder. The dialog, "Move Stardew Valley's files?", lists From, To, Moving (the files and their size) and, on another drive, its room; **Move** shows how far it is, closes, and the row says **Its own**, the new folder, and "Moved *N* files."; the game's row in the list counts it as overridden. **Stop** says "The move stopped" and that every file is back, with **Try again** and **OK**, and the game stays where it was. The paused download: "Stardew Valley's files can't move", saying the downloads aren't finished. The full drive: "There isn't room on E:" (on Linux and macOS, "There isn't room there"), with what the files need and what's free, and **Choose another folder…**. Closing the dialog at any step but while it moves leaves the files where they are; its × while they move stops the move first.
- [ ] **10.3 Old versions.** Choose **Move the old versions to an _archive folder beside it**, then **Keep the newest versions** with 3.
  Each is kept at once: the settings file (10.7) holds `"oldVersions": 3`. The rule applies when a newer version of a file is downloaded from then on.
- [ ] **10.4 Updates.** Choose **Every hour**, and untick **Show a notice when a check finds new updates**.
  Kept at once: closing and starting the app shows them as chosen.
- [ ] **10.5 Theme.** Choose **Dark**, then **Light**, then **As the system is**.
  The app changes at once each time. Close it (**Quit ModShelf**) with **Dark** chosen and start it again: it starts dark.
- [ ] **10.6 Move the library** (Premium only). **Choose another folder…**, and pick another new folder in the test folder.
  "Move the library?" says how many files move, from where to where. **Move**: "The library is in … now." The files are in the new folder, in the same folders, and gone from the old one. **Open folder** in a mod's **…** menu on the Library screen opens the new place.
- [ ] **10.6a Pictures and mod details.** The "Pictures and mod details" card.
  "Saved pictures": "*size* of 512 MB. The oldest go first when it's full.", with a bar. **Clear** empties the test folder's `pictures` folder, and the size says 0 B; the screens download the pictures they show again. Choose **1 GB**, **1 week** under "Mod details" and **Hidden** under "Adult content": the settings file holds `"pictures": { "maxSize": 1024, "adult": "hidden" }` and `"details": { "maxAge": "7d" }`. On Browse (3.9), the adult mods show a struck-through eye instead of a picture. **Shown** shows their pictures as they are. Choose **Blurred (the default)** again.
- [ ] **10.7 Where they're kept.** The bottom of **About**.
  "Settings are kept in …\settings.json." in the test folder. The file holds what you chose.
- [ ] **10.8 The version.** "About ModShelf", in **About**.
  "ModShelf 0.9.0-alpha.0.N (…)", where the part in brackets is the commit you built, as `git rev-parse --short=7 HEAD` shows it. Once a version is tagged, such as `v0.9.0`, a build of that commit shows "ModShelf 0.9.0 (…)".
- [ ] **10.9 Copy diagnostics.** **Copy diagnostics**, then paste into a text editor.
  "The diagnostics are on the clipboard. Paste them into your bug report." The report's first line is the version from 10.8. Then the system, the folders with your home folder as `~`, the settings from 10.1 to 10.5, the library's counts, the downloads by what they're doing, "nexus linked (ApiKey, Premium)" (Free for the free account), and last "Legacy arguments: none", or the deprecated calls an agent made. Nowhere does it hold your account's name, a mod's or file's name, a key or an `nxm://` link.
- [ ] **10.10 Open log folder.** **Open log folder**.
  The system's file manager opens the test folder's `logs` folder, with today's `desktop-….log` in it.
- [ ] **10.11 ModShelf's own updates.** Under the version in "About ModShelf".
  "Updates come with the installed ModShelf. This one runs from where it was built, so it doesn't update itself." No **Check for updates** button, and no "Look for a newer ModShelf when it starts" box. The installed app's updates are checked by [the installer checklist](manual-checklist-installer.md).

## 11. The tray and closing the window

- [ ] **11.1 The first close asks.** Close the main window.
  "Keep ModShelf running?" with **Keep running in the tray** and **Quit ModShelf**. Closing this question with its own close button keeps the window open.
- [ ] **11.2 Keep running.** Close the window again, and **Keep running in the tray**.
  The window goes; the tray icon stays. A download started before closing goes on: open the window again to see.
- [ ] **11.3 Back from the tray.** Click the tray icon.
  The window comes back. **Open ModShelf** in the tray menu does the same, and so does `app` from a terminal.
- [ ] **11.4 Remembered.** Close the window.
  It goes without asking. On the Settings screen, "Closing the window" shows **Keep running in the tray**.
- [ ] **11.5 Check from the tray** (with a watched mod). With the window closed, **Check for updates now** in the tray menu.
  A notice from ModShelf says what the check found, such as "Checked 2 mods with 1 request. No new updates." On Windows, click the notice: the window comes back on the Updates screen, and `(Get-ItemProperty 'HKCU:\Software\Classes\modshelf\shell\open\command').'(default)'` shows the desktop app's path, `--ModShelf:DatabasePath=` with the test folder's database, and `"%1"`.
- [ ] **11.6 The tooltip.** With an update found, as in 8.2 before it's downloaded, hover over the tray icon.
  "ModShelf: 1 update". (On Linux, the tray shows it as the icon's title.)
- [ ] **11.7 Quit closes.** On the Settings screen, choose **Quit ModShelf** under "Closing the window", then close the window.
  ModShelf ends: the tray icon goes. `app` starts it again.
- [ ] **11.8 Quit from the tray.** **Quit ModShelf** in the tray menu.
  ModShelf ends, window and icon.

## 12. Links from websites

Nexus Mods' **Mod manager download** buttons hand a download over with an `nxm://` link, which the system opens with the app registered for them. These checks make ModShelf that app, then give the links back. Note which app opens them before you start: 12.7 gives them back to it. On macOS, the card says ModShelf can open them once it's installed: skip to section 13, since the installer's checklist checks the rest.

- [ ] **12.1 Who opens them.** On the Settings screen, "Links from websites".
  "Vortex opens nxm:// links from Nexus Mods." (or the app that opens them, or "No app opens …"), with **Open them with ModShelf**.
- [ ] **12.2 Take them.** **Open them with ModShelf**.
  "ModShelf opens nxm:// links from Nexus Mods.", and the button reads **Give them back to Vortex** (or **Stop opening them** when no app had them). On Windows, `(Get-ItemProperty 'HKCU:\Software\Classes\nxm\shell\open\command').'(default)'` shows the desktop app's path, `--ModShelf:DatabasePath=` with the test folder's database, and `"%1"`. On Linux, `xdg-mime query default x-scheme-handler/nxm` says `modshelf-nxm.desktop`.
  If instead the card says another app still opens them, "chosen in the system's own settings": on Windows, choose ModShelf for NXM under Settings > Apps > Default apps > Choose defaults by link type, then open the Settings screen again.
- [ ] **12.3 A link while it runs.** Go to the Library screen. On SMAPI's Files tab on the website, click **Mod manager download** on an older file (with the free account, then **Slow download** on the page it opens). Let the browser open ModShelf.
  ModShelf comes forward on the Downloads screen: "Downloading … into …", then "Done". The Library lists the file.
- [ ] **12.4 A waiting download** (free only). In Browse, **Download** another older SMAPI file: it waits, as in 5.1. On the website, start that file's download for mod managers.
  The waiting download goes on without pasting anything, and ends "Done".
- [ ] **12.5 From the tray.** Close the window to the tray (as in 11.2), then click **Mod manager download** on the website for the file of 12.3 again.
  The window comes back on the Downloads screen: "… is in the library already."
- [ ] **12.6 With the app closed.** **Quit ModShelf** from the tray menu, then click **Mod manager download** on SMAPI's main file.
  ModShelf starts on the Downloads screen, with the test folder's library: the Library screen lists the files from earlier checks. The download ends "Done".
- [ ] **12.7 Give them back.** On the Settings screen, **Give them back to Vortex** (or **Stop opening them**).
  The card says what it did in 12.1. On Windows, the command from 12.2 shows the app's own command again (or the key is gone), and `Test-Path HKCU:\Software\ModShelf` says False. On Linux, `xdg-mime query default x-scheme-handler/nxm` names what it did in 12.1, and `~/.local/share/applications/modshelf-nxm.desktop` is gone.
- [ ] **12.8 Clicked after.** Click **Mod manager download** on the website again.
  The app from 12.1 gets the link, or the browser says nothing opens it. ModShelf doesn't.

## 13. Nothing secret in the logs

- [ ] **13.1 The log files.** Close the app, then search its log files:

  ```powershell
  Select-String -Path (Join-Path $test 'logs\desktop-*.log') -Pattern 'key=', 'nxm://', 'apikey'
  ```

  Every line found reads `apikey: *`, if any: the log names the header but never shows its value. No line holds `key=` or `nxm://`.
- [ ] **13.2 What each run is.** Look at the start of each run in the newest `desktop-*.log`, and search the files for Polly:

  ```powershell
  Select-String -Path (Join-Path $test 'logs\desktop-*.log') -Pattern 'ProcessStartLog', 'Polly'
  ```

  Each start of the app has a line such as "ModShelf 1.0.1 (…): the desktop app, process 4100, started by pwsh (process 3900)", its process ID as Task Manager's **Details** shows it. Polly's lines, if any, are warnings: no "Information Polly" line, though the app spoke to Nexus Mods throughout.

## 14. Unlink the account

- [ ] **14.1 Unlink.** In Settings › Accounts, Nexus Mods' **Details**, then **Unlink**.
  "Unlink Nexus Mods?" **Unlink**: "Unlinked. Its stored credentials are deleted." The row says "Not linked". On Windows, `account_nexus.secret` is gone from the test folder's `Secrets` folder.
- [ ] **14.2 Browse needs it.** Open the Browse screen, and **Try again** if it shows a message.
  "Nexus Mods needs your account linked, or refused the one linked. …", with **Go to Accounts**, which opens Settings › Accounts. GameBanana's games are still found in the game picker.

## 15. GameBanana

GameBanana needs no account; 15.11 to 15.14 link a member's public profile, read only: yours, or, without a GameBanana account, `chlorophylls`, the mod's author. The checks use Persona 5 Royal (PC) and P5R Female Protagonist, and download only its small metadata files, of a few hundred bytes.

- [ ] **15.1 A GameBanana game.** Start the app, open the Browse screen, and click the game picker; then type `p5`, then `persona 5 royal`. Press Ctrl+K and type `persona 5 royal` there too.
  Nexus Mods' games and the library's show at once, and the hint under the field says "Type to find any of the *N* games on Nexus Mods, or a game on GameBanana by its name." `p5` finds only Nexus Mods' games: GameBanana's need a word of 3 letters. With `persona 5 royal`, "Finding games on GameBanana…" for a moment, then "Persona 5 Royal (PC) (GameBanana)" among the games, beside Nexus Mods' of that name, each with its site. Quick search finds it the same way. Choose it in the picker.
- [ ] **15.2 The game's rows.** Look at the game's page.
  **Trending**, **Recently added** and **Recently updated**, each with GameBanana's mods, their pictures and likes, as the game's page on the website shows them. A mod GameBanana shows behind a warning, should Trending have one, has its picture blurred and an "Adult content" tag; the other rows leave such mods out.
- [ ] **15.3 Filters.** Open **Filters**.
  The order box offers **Best match**, **Newest**, **Oldest**, **Recently updated**, **Most likes**, **Most downloaded**, **Name, A to Z** and **Name, Z to A**; no "Updated within"; the game's categories (Models, Textures, QOL…); an author box; **Include adult content**; and 20 or 50 per page. Apply **Most likes** and **50** per page, then **Load more**.
  50 mods, then more. When GameBanana's first 50 hold mods it shows behind a warning, the first page lists fewer than 50, and **Load more** goes on after them without repeating any. Ticking **Include adult content** lists them, their pictures blurred.
- [ ] **15.4 Words, author and category.** Search `protagonist`, then clear it and type `chlorophylls` in the author box, then clear that and choose **Models** in the category box.
  Mods matching the words, "Best match" the order; then the author's mods, P5R Female Protagonist among them; then Models mods only. Words with an author or a category at once are refused, saying GameBanana can't search by words and by author or category at once.
- [ ] **15.5 A mod's page.** Paste `https://gamebanana.com/mods/440088` into the search box, and **Search**.
  P5R Female Protagonist: its picture, "by chlorophylls", its version, likes, downloads and last update, its summary, and **Open on GameBanana**. "Files on GameBanana": the mod and its voiceover packs under "Main", their metadata files under "Miscellaneous", each with **Download** and **Save to a folder…**; **Show 1 more file** lists the archived version under "Old versions". "Changelog" shows its latest versions, newest first.
- [ ] **15.6 Download a file.** **Download** on "Japanese voiceover pack update metadata".
  It goes into the library in a moment: the file says "In the library", and the Library screen shows Persona 5 Royal (PC) with GameBanana's banner and "1 mod". With Nexus Mods' mods in the library too, each game shows its site in a chip, and the Library has a **Site** box ([ADR 0069](https://github.com/Valjean15/ModShelf/blob/v1.0.6/docs/adr/0069-sites-shown-where-there-could-be-two.md)): choosing GameBanana shows Persona 5 Royal (PC) alone.
- [ ] **15.7 Its folder and its updates.** In the mod's **…** menu on the Library screen, **Open folder**; then **Check now** on the Updates screen.
  The folder is `Library\gamebanana\16951\P5R Female Protagonist (440088)`, holding the file. The check counts the mod, and finds no update for it.
- [ ] **15.8 Save to a folder.** On the mod's page, **Save to a folder…** on "English voiceover pack update metadata", and pick the test folder.
  The file, 500 bytes, in the test folder, and the Downloads screen lists it done.
- [ ] **15.9 Links it refuses.** Paste each into the Downloads screen's box, and **Download**: `https://gamebanana.com/mmdl/1662079` and `https://gamebanana.com/games/16951`.
  "This GameBanana link names a file but not its mod, so ModShelf can't tell whose it is. Copy the mod's page link instead." Then "This GameBanana link isn't to a mod or its files. Copy a mod's page link."
- [ ] **15.10 Remove it.** In the mod's **…** menu on the Library screen, **Remove from library**.
  The mod leaves the library, its file staying on disk, and Persona 5 Royal (PC) leaves the Library's games.
- [ ] **15.11 Link a profile.** In Settings › Accounts, under "Optional", GameBanana's **Link…**, then **Link your profile**; type `nobody-zz-qq` and link; then the member name.
  The box says ModShelf reads only what anyone can see on the profile, and asks for no password. `nobody-zz-qq`: "GameBanana has no such member, or doesn't show their profile. Check the name, then try again." The name: the card shows the profile's name and picture, and today's date; the bottom of the sidebar shows it too, with "GameBanana".
- [ ] **15.12 Subscribed mods.** On the Browse screen, choose a GameBanana game the profile subscribes to mods of (for `chlorophylls`, Persona 5 Royal (PC)), and **Subscribed mods**; open one of the mods.
  "*N* subscribed mods of *game* on GameBanana.", as the profile's subscriptions on the website list that game's mods (works in progress left out), those the library watches tagged "Watched". The mod's page has no button to subscribe or unsubscribe: ModShelf can only read them.
- [ ] **15.13 Watch all.** Back on the list, **Watch all (*N*)**; then open the Library screen.
  "Watching *N* more mods for updates in the library." (or "Watching 1 more mod…"), each mod tagged "Watched", and the button reads **Watch all (0)**, greyed. The Library lists them under the game, watched. **Tracked mods** on a Nexus Mods game has the same button.
- [ ] **15.14 Unlink it.** In Settings › Accounts, **Unlink** in GameBanana's **Details**, and confirm; then **Subscribed mods** again in Browse.
  The row says "Not linked", and Browse says "GameBanana needs your account linked, or refused the one linked. Link it in Settings › Accounts, then try again.", with a button to it. The mods Watch all watched stay in the library.

## 16. mod.io

mod.io answers nothing without a credential. On [your API Access page](https://mod.io/me/access), copy your **API key**, make a personal **access token** with the `read` scope, and subscribe to Better Inventory UI (`https://mod.io/g/baldursgate3/m/better-inventory-ui1`); revoke the token once the checks are done. The checks use Baldur's Gate 3 and Better Inventory UI, whose live file is about 460 KB.

- [ ] **16.1 The row.** Open Settings › Accounts.
  A row for mod.io under "Needs an account"; **Link…** opens it, saying it needs a linked account, with **Link with an API key**. **Open the API key page** in its dialog opens your API Access page.
- [ ] **16.2 Link the API key.** **Link with an API key**, paste `not-a-real-key`, and **Link**; then paste the API key, and **Link**.
  "mod.io refused the API key. Check it, then try again." Then the card shows "API key", "Without subscriptions" in a tag, and "Linked on *today*", with no picture but the initial.
- [ ] **16.3 A mod.io game.** On the Browse screen, type `baldur` in the game picker, and choose "Baldur's Gate 3 (mod.io)".
  mod.io's games come from its list, beside Nexus Mods' and GameBanana's. **Trending** (the most downloaded today), **Recently added** and **Recently updated**, with mod.io's pictures and positive ratings; a mod the website marks explicit, should Trending have one, has its picture blurred and an "Adult content" tag, and the other rows leave such mods out.
- [ ] **16.4 Filters.** Open **Filters**; then search `better`, choose **Quality of Life** in the category box, type `Caites` as the author, and **Updated within** a week, each in turn.
  The order box offers **Newest**, **Oldest**, **Recently updated**, **Most downloaded**, **Name, A to Z** and **Name, Z to A**; the categories are the game's tags, its types first; "Updated within" is offered. Each narrows the mods as the website's filters do, and they work together.
- [ ] **16.5 A mod's page.** Paste `https://mod.io/g/baldursgate3/m/better-inventory-ui1` into the search box, and **Search**.
  Better Inventory UI: its picture, "by Caites", version 1.4.4.21 (or the website's live one), positive ratings, downloads and last update, and **Open on mod.io**. "Files on mod.io": the live file under "Main", **Show *N* more files** listing its earlier versions for Windows under "Old versions". Under what it needs, ImpUI (ImprovedUI), which opens on its page in ModShelf.
- [ ] **16.6 Download it.** **Download** on the live file; then the Library screen.
  It goes into the library: "In the library", and the Library shows Baldur's Gate 3 with mod.io's logo and "1 mod", in `Library\modio\6715\Better Inventory UI (4228735)`.
- [ ] **16.7 Subscriptions need a token.** Back in Browse, **Subscribed mods**.
  "mod.io couldn't list your subscribed mods: mod.io lists them for an access token only: link one in place of your API key." Settings › Accounts still shows the key linked, not waiting to be linked again.
- [ ] **16.8 Link a token.** In Settings › Accounts, mod.io's **Details**, then **Link with an API key**, paste the token, and **Link**; then **Subscribed mods** in Browse, and **Watch all**.
  The card shows your name and picture, and "Access token". "1 subscribed mod of Baldur's Gate 3 on mod.io.", Better Inventory UI, tagged "Watched" since 16.6; its page has no button to subscribe or unsubscribe. **Watch all (0)**, greyed.
- [ ] **16.9 Links it refuses.** Paste `https://mod.io/g/baldursgate3` into the Downloads screen's box, and **Download**.
  "That mod.io link isn't to a mod: copy the link of a mod's page."
- [ ] **16.10 Unlink it.** In Settings › Accounts, **Unlink** in mod.io's **Details**, and confirm; then search Baldur's Gate 3 in Browse.
  The row says "Not linked", and Browse says "mod.io needs your account linked, or refused the one linked. Link it in Settings › Accounts, then try again.", with a button to it. Better Inventory UI stays in the library. Revoke the token on mod.io.

## 17. DEG Mods

DEG Mods needs no account. The checks use the links of the command line's checklist, section 15: Better Newspapers for New Vegas Bounties II (`$newspapers`), Nipton Rebuilt Remade (`$nipton`), Standalone Driveable Cars v7.11 (`$cars`), and the test post DEG Mods' admin blocked (`$blocked`).

- [ ] **17.1 No account needed.** Open Settings › Accounts.
  DEG Mods under "No account needed": "ModShelf searches its mods, downloads its files and checks them for updates, with no account."
- [ ] **17.2 A DEG Mods game.** On the Browse screen, type `vegas` in the game picker, and choose "Fallout: New Vegas (DEG Mods)".
  DEG Mods' games come from its mods, beside the other sites', after a few seconds the first time. No **Trending** row; **Recently added** and **Recently updated**, with DEG Mods' pictures, those of older mods on DEG Mods' own servers too (Smook's Police Gear Pack's among them), no approval and no downloads; the log has no "couldn't be downloaded" for a picture from `bs.degmods.com`; a mod DEG Mods marks NSFW is left out unless **Include adult content** is ticked.
- [ ] **17.2a Covers.** In the game picker's list, look at Fallout: New Vegas (DEG Mods) and Street Fighter 6 (DEG Mods); after 17.5, at the Library's games.
  Each has its cover, the game's wide picture from DEG Mods' games database (Steam's for most games), a few seconds after the first listing of a run; the log has "DEG Mods' games database has covers for *N* of its *M* games" once a run. A game the database lacks shows its initial.
- [ ] **17.3 Filters.** Open **Filters**.
  The order box offers **Newest**, **Oldest**, **Recently updated**, **Name, A to Z** and **Name, Z to A**; no category; author and "Updated within" are offered. An author is their `npub1…`, as the mods' cards name them.
- [ ] **17.4 A mod's page.** Paste the Better Newspapers link into the search box, and **Search**.
  Its picture, "by npub1…", version 1.0, last update, and **Open on DEG Mods**. "Files on DEG Mods": the first under "Main", the LE version and the alternative texture under "Optional".
- [ ] **17.5 Download it.** **Download** on the main file; then the Library screen.
  It goes into the library from `blossom.primal.net`, its SHA-256 checked: "In the library", and the Library shows Fallout: New Vegas with "1 mod", in `Library\degmods\fallout_ new vegas\Better Newspapers for New Vegas Bounties II (…)`.
- [ ] **17.6 Only on DEG Mods' server.** Paste the Nipton Rebuilt Remade link into the Downloads screen's box, and **Download**.
  The download says "Waiting for you: download it from its page, and ModShelf takes the file from your downloads folder", with **Open the page** and **Choose the file…**, and no **Paste link…**; above the list, "1 file waits for you on DEG Mods. Download it from its page there, and ModShelf takes it from your downloads folder." **Choose the file…** opens in your Downloads folder: pick another file, such as Better Newspapers' from the library. "That file wasn't taken": "That file isn't NRR1.3.7.zip: its checksum isn't the one DEG Mods gives. It's left where it was, and the download still waits for you." The file is where it was, and the download still waits.
- [ ] **17.6b From the browser.** **Open the page**: it opens the mod's page, where DEG Mods shows its ad; download the file there, into the browser's usual Downloads folder.
  A few seconds after the browser finishes, the download ends "Done", its SHA-256 checked: the file has left the Downloads folder for Nipton Rebuilt Remade's folder in the library.
- [ ] **17.6c Choose the file.** In Settings › Library › "Your browser's downloads", **Choose another folder…** and pick the test folder. On Nipton Rebuilt Remade's page in Browse, **Download** on "Nipton Rebuilt Remade (Christmas Add-On)"; on the Downloads screen, **Open the page**, and download it there into your Downloads folder. Then **Choose the file…**, and pick it in your Downloads folder.
  The card shows the test folder, the settings file holds `"downloads": { "browserFolder": "…" }`, and "Your system's Downloads folder." is gone. The download keeps waiting once the browser has the file, since ModShelf watches the test folder; **Choose the file…** opens there. Picked, the file moves into the library, and the download ends "Done". **Use the system's Downloads folder** puts the card back, and `"downloads"` leaves the settings file.
- [ ] **17.6a A file elsewhere.** Paste the Standalone Driveable Cars link into the Downloads screen's box, and **Download**.
  No browser opens: the download runs in ModShelf, from `f.rpghq.org`, 470 MB. Cancel it once it's under way.
- [ ] **17.7 Moderation.** Paste the blocked test post's link into the Downloads screen's box, and **Download**.
  "DEG Mods' moderation hides this mod, so ModShelf doesn't download it."
- [ ] **17.8 Remove it.** On the Library screen, remove Better Newspapers, and delete its file.
  The game leaves the Library.

## 18. Games on this PC (Steam)

Run it once, in the Premium run, after section 17, on a computer with Steam and a few games installed, Skyrim Special Edition among them if you have it. ModShelf only reads Steam's files: nothing in Steam changes.

- [ ] **18.1 The games found.** Open Settings › Games.
  "Games on this PC" comes last, under "Games' own settings": "Reading the games on this PC…" with a bar while the sites' games are read, each game listed at once and its matches filled in as each site answers; then "Steam: *N* games installed, *M* with a site's game.", the games as Steam's library lists them, by name, without Proton or the Steam Linux Runtime, nor a game still downloading. Each is one compact row: its name, a pill per site with its game, such as "Nexus Mods", "mod.io" and "DEG Mods" for Stardew Valley (the site's name alone when the game has the installed game's name; hover for the whole of it, such as "Nexus Mods: Stardew Valley"), or "No site's game yet", and **Choose…**. The log has "Steam has *N* games installed in *L* library folders", and no folder's path.
- [ ] **18.1a Many games.** Type `star` in "Find an installed game", clear it, then turn on **Without a site's game**. In "Games' own settings" above, type `valley` in "Find a game".
  `star` keeps the installed games whose names, or their games' names, have a word starting with it; one no game has says "No installed game's name has “…”.". **Without a site's game** counts them and shows those alone. "Find a game" leaves Stardew Valley and says "1 of *N* games". Both lists scroll on their own, inside the page, smoothly with a hundred games or more, and the games' covers appear as their rows scroll into view.
- [ ] **18.2 Choose its game.** **Choose…** on The Elder Scrolls V: Skyrim Special Edition (or another game whose name the sites spell otherwise), type `skyrim special`, and choose Skyrim Special Edition of Nexus Mods.
  The dialog says "The Elder Scrolls V: Skyrim Special Edition: choose its game on a site, below, or say a site has none.", the game picker in it lists every site's games, GameBanana's by name. Chosen, it closes, and the row's pill says "Nexus Mods: Skyrim Special Edition" in the accent colour, its tooltip "Nexus Mods: Skyrim Special Edition, chosen". The settings file holds `"installedGames": { "steam/489830": { "nexus": "skyrimspecialedition" } }`.
- [ ] **18.3 None here, then by name.** **Choose…** on a game with a match by name, and **None here** beside its site; then **Choose…** again, and **Match by name**.
  The dialog lists only the sites with a game or a choice. **None here** closes it, and the row's pill says "*Site*: none", faint, the settings file holding `null` for that site. **Match by name** brings the game of the same name back, and the game leaves `installedGames` (the section goes when no game is left).
- [ ] **18.4 In Browse.** On the Browse screen, choose **All sites** in the site box, and click the game picker. Type a word of an installed game's Steam name that its site's name lacks, such as `elder`. Then choose **Nexus Mods** in the box, and open the picker again.
  "On this PC (Steam)" comes first, each installed game's games on the sites, each with its site, a game listed once however many installed games match it; "Your games" follow, without those. `elder` finds Skyrim Special Edition by the installed game's name. With **Nexus Mods**, only Nexus Mods' games of this PC. Choosing one searches its mods, as any game does.
- [ ] **18.5 A name two games share.** Only if a row in 18.1 has a warm pill saying "*Site*: *N* games": open Browse's picker on that site.
  Both games show under "On this PC (Steam)", each saying "*key*, one of the games of this name". Choosing one keeps it for the installed game: Settings › Games then shows the pill "*Site*: *name*" in the accent colour, and Browse lists that one alone.
- [ ] **18.6 Steam's games changed.** Install or uninstall a small game in Steam (or move one to another library folder), then open Settings › Games again.
  The list follows Steam's: read again each time Settings › Games shows, and each time Browse shows. A game uninstalled keeps its choices in the settings file, for when it's back.

## 19. Lists and collections

Run it in both runs, after section 8, with a few mods in the library. For the collection, have the link of a small
public collection on Nexus Mods at hand. Nothing here installs anything.

- [ ] **19.1 Export.** On the Library screen, **Export list…**, and save it. Then open a game, select two of its mods, and
  **Export list…** there.
  The save dialog suggests `library.modshelf-list.json`, then the game's key; a message says how many mods were
  exported, and where. The second file holds the two selected mods alone.
- [ ] **19.2 Import a list.** Remove one of the mods, then **Import list…** › **From a list file…**, and choose the first file.
  The dialog says how many mods are new and in the library already, and how many files it would download. **Only watch
  the mods** says none would be. **Import** watches the mod again and, with downloads chosen, queues its files; the
  dialog then says what it did.
- [ ] **19.3 Import a collection.** **Import list…** › **From a collection link…**, paste the collection's link, and
  **Read collection**.
  The dialog's title names the collection, its facts count its mods and files, and, when it has them, the files Nexus
  Mods no longer offers and what it needs from elsewhere, each with **Open page**, which opens the page in the browser.
  The optional files' choice counts them. **Only watch the mods**, then **Import**: the mods are watched, nothing is
  downloaded, nothing installed.
- [ ] **19.4 Refusals.** **From a collection link…** with `https://www.nexusmods.com/stardewvalley/mods/2400`, then with
  a collection link whose slug doesn't exist.
  "That link isn't to a collection ModShelf can read…", then "The site has no such collection." (or what Nexus Mods
  said of it), each under "The collection couldn't be read".

## 20. A mod that left its site

Run it once, in the Premium run, with the command line's section 18 done just before, its mod not yet forgotten, and the
app closed while it ran.

- [ ] **20.1 Said so.** Open the app, and the hidden mod's game in the Library.
  Its row's first status is "Gone from Nexus Mods", in the problem colour, its tooltip saying since when, and **Gone from their site 1**
  shows beside the other toggles, narrowing to it. Without a gone mod, that toggle isn't there.
- [ ] **20.2 Its page.** Open the mod.
  "Gone from Nexus Mods since *day*: your copies of its files may be the only ones left, and the details here are the
  last ones seen.", the details it had before (its picture and summary, if any), and each of your files of it tagged
  **Only copy**.
- [ ] **20.3 In the activity.** **Recent activity**, then **Show** › **Mods that left their site**.
  "Left its site" with the mod, and that your copies may be the only ones left.

## 21. Endorse

Run it once, in the Premium run. Endorsing changes your account on Nexus Mods for everyone to see: use a mod of the
library you downloaded with this account and are happy to endorse, such as SMAPI, and note how it stands on its page on
the website first, since abstaining afterwards records an abstention.

- [ ] **21.1 On a mod's page.** Open SMAPI's page from the Library, then **Endorse**; then click it again.
  The button says "Endorse" until the site answers whether you endorsed it, "Endorsed" once you have, and the page says
  "Nexus Mods has your endorsement."; the website shows it. Clicked again, it abstains: "You chose to abstain on Nexus
  Mods.", the button back to "Endorse". If you'd endorsed SMAPI before, endorse it again.
- [ ] **21.2 From the Library.** In Stardew Valley's mods, turn on **Not endorsed**, select SMAPI and a mod watched only,
  which this account never downloaded, then **Endorse (2)**, and **Endorse** in the question.
  **Not endorsed** counts the mods you haven't endorsed, and narrows to them. The question says "Endorse these 2 mods on
  Nexus Mods?" and names them. SMAPI is endorsed, unselected, and leaves **Not endorsed**; the other stays selected, and
  "Some mods weren't endorsed" says why, in Nexus Mods' words. Nothing offers **Undo**. Abstain on SMAPI's page after, if
  you hadn't endorsed it before.
- [ ] **21.3 Without an account.** Unlink the account in Settings › Accounts (link it again after), and open SMAPI's page.
  **Endorse** shows, and clicked, says Nexus Mods needs a linked account; the log has one line that the endorsements
  couldn't be read, without a stack trace.

## 22. Archives from another mod manager

Run it once, in the Premium run, with a folder of Stardew Valley archives the library doesn't have, as for the command
line's section 20: some with Mod Organizer 2's notes, one named as Nexus Mods names them, a renamed copy, and one from
elsewhere.

- [ ] **22.1 The game, then the folder.** On the Library's games, **Import archives…**; choose Stardew Valley, then the
  folder.
  "Which game are the archives of?", with every site's games to choose from; then "Choose the folder of Stardew Valley's
  archives"; then the dialog: "*N* archives in …. Identifying them reads each one, and takes about *M* requests to Nexus
  Mods."
- [ ] **22.2 Identify.** **Identify**.
  A progress bar while it reads them, with **Stop**; then **To copy**, how many, of how many mods new to the library;
  **Unknown**; and each archive, by its Mod Organizer note, its name or its content, or unknown and why, muted.
- [ ] **22.3 Copy.** **Copy into the library**.
  "Copied *N* archives into the library. Watched *K* new mods." Stardew Valley's mods list them, each with its file;
  **Recent activity** shows each as found. The folder's files are as they were.
- [ ] **22.4 On the game's page.** Open Stardew Valley, **Import archives…**, and the same folder.
  No game is asked; **Identify** says each copied archive is "In the library already, as …"; **To copy** says "None",
  and **Copy into the library** is off.

## 23. Download with requirements

Run it once, in the Premium run, with SMAPI in the library, and a Stardew Valley Content Patcher pack whose page's
Requirements list Content Patcher and SMAPI, neither the pack nor Content Patcher in the library (as for the command
line's section 21).

- [ ] **23.1 The menu beside Download.** Open the pack's page in Browse. Beside its main file's **Download**, open the
  menu, then **Download with requirements…**.
  "Download *pack* with its requirements", "With *file*, and the mods it needs that you tick.", "Reading what it
  needs…" for a moment; then each requirement: Content Patcher ticked, "Newest main file: …"; SMAPI "In library", not
  tickable; anything off the site "Off the site", with **Open page**. The note says the site's list can be wrong, and
  nothing is installed. **Download (1)**.
- [ ] **23.2 Deeper.** Tick **Include their requirements too**, then untick it.
  It reads again: anything Content Patcher needs that isn't listed already shows under it, "Needed by Content Patcher";
  SMAPI isn't listed twice. Unticked, those go, and Content Patcher stays ticked as it was.
- [ ] **23.3 Download.** **Download (1)**.
  It says what it queued; the Downloads screen has the pack's file and Content Patcher's. Once done, the Library lists
  both mods, watched. The dialog's button says **OK**.
- [ ] **23.4 What's missing.** Open Content Patcher's page from the Library, then **Download what's missing…** in its
  Requirements.
  "Download what Content Patcher needs": SMAPI "In library", "The library has every mod it needs, or is downloading
  them.", and **Download** off.

## 24. Thunderstore

Run it once, in the Premium run. Thunderstore needs no account. The checks use Hades 2's community and Jowday's
DamageMeter, as the command line's section 22 does.

- [ ] **24.1 Browse.** In Browse, choose Thunderstore in the site box, then Hades 2.
  "Hades 2 (Thunderstore)" with its picture; after the listing is read, a few seconds the first time, its packages,
  last updated first, each with its icon, likes and downloads, and no deprecated one. **Filters** offers last updated,
  newest, downloads, likes, name and size, either way, and the community's categories. No **Trending** row.
- [ ] **24.2 A package's page.** Search `damage`, open DamageMeter.
  Its icon, "by Jowday", its version, likes and downloads; "Files on Thunderstore" lists its newest version with
  **Download**, and **Show *N* more files** its older versions; its changelog; and "Requirements", its dependencies,
  each opening on its page in ModShelf.
- [ ] **24.3 Download with requirements.** Beside **Download**, the menu's **Download with requirements…**, then
  **Download**.
  The dependencies the library lacks are ticked; once done, the Library lists DamageMeter and each, watched, under
  Hades 2 (Thunderstore). Nothing is extracted.
- [ ] **24.4 Install with Mod Manager.** Settings › Links from websites: Thunderstore's `ror2mm://` links, **Open them with
  ModShelf**. On DamageMeter's page on the website, an older version's **Install**. Then **Give them back**. Skip it on
  macOS, unless the app is installed.
  The row names the app that had them, such as r2modman. The click brings ModShelf forward on the Downloads screen, and
  that version downloads into the library.
- [ ] **24.5 Updates.** On the Updates screen, **Check now**.
  The check covers Hades 2's packages with one read of its listing, and finds no update for DamageMeter: the library has
  its newest version.

## 25. Free up space

Run it once, in the Premium run, after 24. Clutter Hades 2's part of the library as the command line's section 23 does,
before its checks: ModUtil 4.0.0 archived, SJSON not watched, and `Readme.txt` in ModUtil's folder.

- [ ] **25.1 What could go.** Open Hades 2 on the Library, then **Free up space…** at its top.
  "Free up space in Hades 2", a moment of "Asking the sites which files they still offer…", then "3 files can go, …" and three
  groups, each with its note and total: **Archived old versions**, ticked, with SGG_Modding-ModUtil-4.0.0.zip, "ModUtil ·
  thunderstore/hades-ii/ModUtil (SGG_Modding-ModUtil)/_archive" and its size; **Files of mods not watched**, unticked,
  with SJSON's zip; **Files that match nothing**, unticked, with Readme.txt. The note says deleted files go for good.
  **Delete selected (46.6 KB)…**.
- [ ] **25.2 Ticking.** Tick **Files that match nothing**, then untick and tick its file.
  Its file is ticked with it, and the button's size grows by Readme.txt's; unticking the file unticks the group, and
  the size shrinks again.
- [ ] **25.3 Delete.** With the archived version and Readme.txt ticked, **Delete selected (…)…**.
  "Delete the selected files?", "Delete 2 files, … for good? They don't go to the trash." **Delete**: "Deleted 2 files,
  freeing …", and **OK**. Hades 2's size on the Library drops, its archived size goes; ModUtil's `_archive` folder and
  Readme.txt are gone from disk. **Recent activity**: "Deleted ModUtil 4.0.0 (4.0.0) from disk and the library." and
  "Deleted Readme.txt, which matched none of the mod's files, from disk."
- [ ] **25.4 Every game.** Back on the Library's games, **Free up space…**.
  "Free up space", with SJSON's zip under **Files of mods not watched**, beside what other games' sections left, if
  anything; nothing of Hades 2's that 25.3 deleted. **Cancel**.

Then, in Settings › Library, set old versions back as they were.

## 26. Show contents

Run it once, after 24, with DamageMeter's zip in the library.

- [ ] **26.1 What it holds.** On DamageMeter's page, its zip's **…**, then **Show contents…**.
  "What's in Jowday-DamageMeter-<version>.zip", "*N* files in *M* folders, … unpacked, in a zip archive. Nothing is
  extracted.", the tree with README.md chosen and its text beside it, in a fixed-width font. Each folder's arrow opens
  and closes it, its size its files' together; **Open or close every folder** opens them all, then closes them.
- [ ] **26.2 Other files.** Choose `manifest.json`, then `icon.png`.
  The manifest's JSON shows in place of the readme; `icon.png` isn't text, so the readme or manifest stays. Nothing new
  is in DamageMeter's folder. **Close**, or Escape, closes it.
- [ ] **26.3 Only for archives.** A file of a mod that isn't a `.zip`, `.7z` or `.rar`, such as a `.esp` or a `.json`,
  if the library has one; and a file missing from disk, if one is.
  Its **…** menu has no **Show contents…**.

## 27. CurseForge

With your own CurseForge API key, made on the console's API keys page (console.curseforge.com).

- [ ] **27.1 Link the key.** Before linking, on Browse, pick CurseForge's Minecraft. Then Settings › Accounts: CurseForge
  under "Needs an account". **Link…**, and back to Browse.
  Before linking, Browse says CurseForge needs your account linked, in its rows too. **Link…** opens the console's API
  keys page and asks for the key. Pasted, the row says "CurseForge API key" with "API key". Back on Browse, the rows list
  Minecraft's mods without choosing it again. A key made minutes before can still be refused for a while, searches
  longest: wait, then show Browse again.
- [ ] **27.2 Browse.** On Browse, pick CurseForge's Minecraft, choose the class **Mods**, and search `map`.
  Minecraft's Mods with their downloads, the most popular first; the orders are popularity, downloads, when updated, when
  released and name. A mod's page lists its builds for each Minecraft version and loader.
- [ ] **27.3 Download.** On Mod Menu's page, **Download** its newest main file.
  It downloads into the library, its SHA-1 checked. The Library shows it under CurseForge's Minecraft.

## Clean up

If a run stopped before 12.7, give the links back on the Settings screen first: their registration starts ModShelf on the test folder. After both accounts, quit the app from the tray menu, then:

```powershell
Remove-Item -Recurse -Force $test
Remove-Item Env:ModShelf__DatabasePath, Env:ModShelf__SecretsFolder, Env:ModShelf__SecretScope
```

On Windows, the notices registered `modshelf://` links for this test folder's app (11.5). Remove them; an installed ModShelf registers them again before its next notice:

```powershell
Remove-Item -Recurse HKCU:\Software\Classes\modshelf -ErrorAction SilentlyContinue
```

On macOS and Linux, unlinking already removed the keys from the Keychain or the keyring.

## Results

Copy this table into the release's notes or issue, and mark each check ✅, ❌ or – (not run). For a ❌, add what you did and what the app showed, with any key or `nxm://` link removed, and the matching lines of the log.

| Check | Premium | Free | Notes |
|---|---|---|---|
| 1.1 Window and setup | | | |
| 1.2 Closing the setup | | | |
| 1.3 Its pages | | | |
| 1.4 Done | | | |
| 1.5 Tray icon | | | |
| 1.6 One app at a time | | | |
| 1.7 The window comes back as it was | | | |
| 1.8 A narrow window | | | |
| 1.9 The database writes ahead | | | |
| 2.1 The row | | | |
| 2.2 Wrong key refused | | | |
| 2.3 API key page | | | |
| 2.4 Key links the account | | | |
| 2.5 Check | | | |
| 2.5a Requests running low | | | |
| 2.6 Linked from the command line | | | |
| 2.7 What needs attention | | | |
| 2.8 The ways in | | | |
| 3.1 Games | | | |
| 3.1a Games by name | | | |
| 3.1b The site box | | | |
| 3.2 Search | | | |
| 3.2a The game's rows | | | |
| 3.2b The game chosen last, and its × | | | |
| 3.3 Order and pages | | | |
| 3.3a Size, name and unique downloads | | | |
| 3.3a2 Endorsements | | | |
| 3.3b Time window, category and page size | | | |
| 3.3c Chips, Close and Reset | | | |
| 3.3d Each game keeps its own | | | |
| 3.4 Author | | | |
| 3.5 Mod's page | | | |
| 3.6 Link in the search box | | | |
| 3.7 Links it refuses | | | |
| 3.8 Previews | | | |
| 3.8a Many cards | | | |
| 3.8b Small pictures | | | |
| 3.9 Adult pictures | | | |
| 3.10 Select mods | | | |
| 4.1 From a mod's page | | – | |
| 4.2 In the library | | – | |
| 4.3 Again | | – | |
| 4.4 Old version | | – | |
| 4.5 Delete a file | | – | |
| 4.6 Pictures in the library | | – | |
| 4.7 A library mod's page | | – | |
| 4.8 A file missing from disk | | – | |
| 4.9 Offline | | – | |
| 4.10 Recent activity | | – | |
| 5.1 It waits for you | – | | |
| 5.2 The page | – | | |
| 5.3 Not a link | – | | |
| 5.4 The link | – | | |
| 5.5 Another file's link | – | | |
| 5.6 The link in the box | – | | |
| 5.7 The file's page | – | | |
| 5.8 The file from the browser | – | | |
| 6.1 A folder of your own | | | |
| 6.2 Again | | | |
| 7.1 Pause | | | |
| 7.2 Resume | | | |
| 7.3 Quit halfway | | – | |
| 7.4 Cancel | | | |
| 7.5 The summary and tabs | | | |
| 8.1 An old version | | | |
| 8.2 Check now | | | |
| 8.2a The update on the mod's page | | | |
| 8.2b What it needs | | | |
| 8.2c A game's mods | | | |
| 8.2d Select mods | | | |
| 8.2e Watch, unwatch and remove the selection | | | |
| 8.3 Changes | | | |
| 8.3a Pin, skip and a note | | | |
| 8.3b Undo | | | |
| 8.4 Download the update | | | |
| 9.1 Unwatch | | | |
| 9.2 Watch from Browse | | | |
| 9.2a The games | | | |
| 9.2b One site | | | |
| 9.2c The game picker | | | |
| 9.2d Quick search | | | |
| 9.3 Track | | – | |
| 9.4 Untrack | | – | |
| 9.5 Remove from the library | | | |
| 9.6 Rescan | | | |
| 9.7 Download selected | | | |
| 10.0 Categories and search | | | |
| 10.1 Folder patterns | | | |
| 10.1a Each screen's previews | | | |
| 10.2 A game's own settings | | | |
| 10.2a Browse as a game says | | | |
| 10.2b Hidden games | | | |
| 10.2c A game's gear | | | |
| 10.2d A game's previews | | | |
| 10.2e A change from the command line | | | |
| 10.2f A game's own folder | | | |
| 10.2g Add a game by its name | | | |
| 10.2h A game's folder in Settings | | | |
| 10.3 Old versions | | | |
| 10.4 Updates | | | |
| 10.5 Theme | | | |
| 10.6 Move the library | | – | |
| 10.6a Pictures and mod details | | | |
| 10.7 Where they're kept | | | |
| 10.8 Version | | | |
| 10.9 Copy diagnostics | | | |
| 10.10 Open log folder | | | |
| 10.11 ModShelf's own updates | | | |
| 11.1 First close asks | | | |
| 11.2 Keep running | | | |
| 11.3 Back from the tray | | | |
| 11.4 Remembered | | | |
| 11.5 Check from the tray | | | |
| 11.6 Tooltip | | | |
| 11.7 Quit closes | | | |
| 11.8 Quit from the tray | | | |
| 12.1 Who opens them | | | |
| 12.2 Take them | | | |
| 12.3 A link while it runs | | | |
| 12.4 A waiting download | – | | |
| 12.5 From the tray | | | |
| 12.6 With the app closed | | | |
| 12.7 Give them back | | | |
| 12.8 Clicked after | | | |
| 13.1 Log files | | | |
| 13.2 What each run is | | | |
| 14.1 Unlink | | | |
| 14.2 Browse needs it | | | |
| 15.1 A GameBanana game | | – | |
| 15.2 The game's rows | | – | |
| 15.3 Filters | | – | |
| 15.4 Words, author, category | | – | |
| 15.5 A mod's page | | – | |
| 15.6 Download a file | | – | |
| 15.7 Its folder and updates | | – | |
| 15.8 Save to a folder | | – | |
| 15.9 Links it refuses | | – | |
| 15.10 Remove it | | – | |
| 15.11 Link a profile | | – | |
| 15.12 Subscribed mods | | – | |
| 15.13 Watch all | | – | |
| 15.14 Unlink it | | – | |
| 16.1 The row | | – | |
| 16.2 Link the API key | | – | |
| 16.3 A mod.io game | | – | |
| 16.4 Filters | | – | |
| 16.5 A mod's page | | – | |
| 16.6 Download it | | – | |
| 16.7 Subscriptions need a token | | – | |
| 16.8 Link a token | | – | |
| 16.9 Links it refuses | | – | |
| 16.10 Unlink it | | – | |
| 17.1 No account needed | | – | |
| 17.2 A DEG Mods game | | – | |
| 17.2a Covers | | – | |
| 17.3 Filters | | – | |
| 17.4 A mod's page | | – | |
| 17.5 Download it | | – | |
| 17.6 Only on DEG Mods' server | | – | |
| 17.6b From the browser | | – | |
| 17.6c Choose the file | | – | |
| 17.6a A file elsewhere | | – | |
| 17.7 Moderation | | – | |
| 17.8 Remove it | | – | |
| 18.1 The games found | | – | |
| 18.1a Many games | | – | |
| 18.2 Choose its game | | – | |
| 18.3 None here, then by name | | – | |
| 18.4 In Browse | | – | |
| 18.5 A name two games share | | – | |
| 18.6 Steam's games changed | | – | |
| 19.1 Export | | | |
| 19.2 Import a list | | | |
| 19.3 Import a collection | | | |
| 19.4 Refusals | | | |
| 20.1 Said so | | – | |
| 20.2 Its page | | – | |
| 20.3 In the activity | | – | |
| 21.1 On a mod's page | | – | |
| 21.2 From the Library | | – | |
| 21.3 Without an account | | – | |
| 22.1 The game, then the folder | | – | |
| 22.2 Identify | | – | |
| 22.3 Copy | | – | |
| 22.4 On the game's page | | – | |
| 23.1 The menu beside Download | | – | |
| 23.2 Deeper | | – | |
| 23.3 Download | | – | |
| 23.4 What's missing | | – | |
| 24.1 Browse | | – | |
| 24.2 A package's page | | – | |
| 24.3 Download with requirements | | – | |
| 24.4 Install with Mod Manager | | – | |
| 24.5 Updates | | – | |
| 25.1 What could go | | – | |
| 25.2 Ticking | | – | |
| 25.3 Delete | | – | |
| 25.4 Every game | | – | |
| 26.1 What it holds | | – | |
| 26.2 Other files | | – | |
| 26.3 Only for archives | | – | |
| 27.1 Link the key | | – | |
| 27.2 Browse | | – | |
| 27.3 Download | | – | |
