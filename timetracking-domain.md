# Time Tracking Domain Skill

Main domain concepts:

Client
Project
Task
TimeEntry

Relationships:

Client → Projects
Project → Tasks
Task → TimeEntries

TimeEntry represents a tracked time interval.

Fields:

StartTime
EndTime

If EndTime is null, the timer is running.

Duration is computed from StartTime and EndTime.

Rules:

* Only one active TimeEntry per task.
* Starting a timer creates a TimeEntry with EndTime = null.
* Stopping a timer sets EndTime.
