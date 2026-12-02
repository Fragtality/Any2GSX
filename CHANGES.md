### App
- Added Menu Callback to automatically select first Entry in the Multi-Jetway Menu
  - So typically "Auto dock", "Undock all" or the preferred Door
- Changed Handling/Reaction to Jetway Service and Operate State Changes
  - Close Door(s) when Service State is unequal 5/Active
  - Open Door(s) when Operate State is equal 6/Completed and Service State 5/Active
- Fixed Jetway IsConnectable Check to include Operating State
- Changed Jetway-Door-Sync to also control Standard Doors (when the Plugin has enabled that Sync and when the GSX Aircraft Profile uses a standard Open/Close Check)
- Changed Order of Reposition and initial Fuel/Payload set (initial is now before Reposition)
- Added generic Setting to indicate Support for Multi-Jetway on the Aircraft (default false)
  - When set to true, both front Exits 1 & 2 (if available) will be operated on Multi-Jetway-Connection
- Added Mechanic to update/add Profile Options on Plugin Update
  - Only applies to the Plugin Default Profile - Clones will not be updated
- Changed Version Check to also include updated Profiles installed from the Repository
  - The Update All Button includes updating these Profiles if detected
  - Only applies to the original Name (and doesn't apply to Clones either)
  - Only applies to Profiles installed/updated after this App Update
  - The Update Mechanic is the same as the current Re-Import of a Profile: the old one will be deleted and imported again


### Plugin Interface
- Added Method GetSupportMultiJetway to Aircraft Interface to report Support for Multi-Jetway
  - Base Implementation reads generic Setting
  - Binary and Lua Plugins can override the Method if needed
- Added Property ProfileVersion in ISettingProfile
- Added Field UpdatePluginSettings in Manifest to update/add PluginSettings on Plugin Update
  - Works for plugin-specific and generic Settings
  - Requires full Key, only supports simple Types (bool, number, enum, string)
- Added Field UpdateProfileProperties to update/add Profile Properties on Plugin Update
  - Name exactly as seen in ISettingProfile, only supports simple Types (bool, number, enum, string)
- Removed Constraint for Custom Doors only on Jetway-Sync
  - If the Plugin has the DoorSync Flag PaxJetway set, standard Doors are also synced without custom Plugin Code