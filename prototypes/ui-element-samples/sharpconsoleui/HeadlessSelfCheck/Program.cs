using HeadlessSelfCheck;

var report = new CheckReport();
LayoutAndScrollChecks.Run(report);
PanelChecks.Run(report);
StateAndEventChecks.Run(report);
FollowUpChecks.Run(report);

// Keep native appearance/input/cleanup explicitly outside the headless result.
report.NotRun("R3-checkbox-spacing", "Visual checkbox spacing requires a real terminal capture.");
report.NotRun("R3-tab-header-spacing", "Visual tab header spacing requires a real terminal capture.");
report.NotRun("R3-p-intermediate", "Intermediate mixed glyph requires a real terminal capture.");
report.NotRun("R3-p-final", "Final checked glyph and visible event require a real terminal capture.");
report.NotRun("R3-modal-ui", "Dialog close and repeated open/close require a real terminal session.");
report.NotRun("R3-modal-tab-click-ui", "Pointer hit target while modal requires Herdr mouse injection.");
report.NotRun("R2-padding-hover", "Visual padding, TabSpacing and hover styling require a real terminal capture; the headless model has no theme.");
report.NotRun("R2-p-visible", "Visible event-line retention after the one-second timer requires a real terminal capture.");
report.NotRun("H-V6-shell", "Shell usability after normal exit is a real-terminal observation; headless checks do not start or stop a terminal.");

report.WriteToConsole();
