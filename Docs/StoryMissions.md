# Campaign chronicle & reactive world missions

The original five survival chapters are unchanged: recover the clinic kit, return home, survive the night, repair the radio, and restore the pump. County survey and walker-clearing side tasks remain available from **Earlier pages** in the field journal.

## After the Dawn

After the water mission, the HUD and journal advance to a second campaign act automatically:

| Chapter | Real gameplay condition | Destination |
|---|---|---|
| The last broadcast | Restore the detention breaker and broadcast at County dispatch | Police station staircase and upstairs radio |
| The fire crew's trail | Inspect the ground-floor fire crew dispatch log | Fire station |
| The green signal | Read the freight manifest, restore workshop electricity, use scrap to test/repair the signal | Rail workshop |
| A county worth saving | Return alive to the shelter, outside combat, and file the network report in Chronicle | Shelter |

Credit is based on persistent world flags and existing physical interactions, so earlier legitimate exploration is recognized rather than requiring a replay of one-time actions. The network report provides two fuel directly to the shelter locker; insufficient locker room leaves the report pending. The old regional-recovery milestone uses the original five-step stage, and remains independent.

## World event: The storm aid call

The mission starts automatically with the existing Rainbreak encounter during rain near Bramble lodge. The trail-crew medicine cache appears as before, surrounded by infected seeking shelter. Chronicle shows an eight in-game hour recovery window. The player can track the event separately from the main campaign.

The mission progresses only after the real crate is opened, searched, and medicine is legally taken into the player's pack. A generic medicine pickup, insufficient pack space, or a remote action cannot satisfy it. The report can be filed only at the safe home shelter, after recovery, for a first-aid kit. The original medicine is kept by the player. If the recovery deadline expires, the report is lost, but the physical cache can still be looted. No cache or event payouts are respawned or repeated.

The event's state, deadline, campaign report, and selected tracking persist in standard version-one saves. An already-earned story or event reward cannot be duplicated after reload. A legacy save can still trigger the event on returning to a previously discovered, unlooted Rainbreak cache during rain.

## Regression coverage

`Tests/StoryMissionChecks.cs` exercises both flows through the normal model action interface: gate checks, map bearing, real fixture interactions, deadline, capacity guard, and reward idempotence. `Assets/Tests/EditMode/StoryMissionTests.cs` also tests save/load in progress, completion, and expiry.
