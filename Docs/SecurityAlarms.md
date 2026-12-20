# Hospital and police security alarms

Opening Mercy Hospital's pharmacy or one of the secured police doors now starts a continuing local security alarm. Its visible red beacon marks an isolator, and the HUD and indoor minimap show the alarm while it needs attention.

The alarm repeatedly draws existing infected toward its sound on that floor. It doesn't spawn new enemies and does not tick while another floor or area is being simulated. Players can temporarily turn off the original circuit breaker to quiet the system, but restoring electricity makes it active again. Cross the floor to the wall-mounted **Security alarm isolator** and choose **Isolate alarm** to permanently turn it off. At the police station a later door release cannot restart an isolated alarm.

Both original story paths and all original fixture IDs remain unchanged. The active or isolated state is saved. A pharmacy or police door opened in an older save does not start alarming on load.

Evidence: `Builds/Reports/SecurityAlarms`, with physical counterplay checks, save tests and red-beacon screenshots from the Mac player.
