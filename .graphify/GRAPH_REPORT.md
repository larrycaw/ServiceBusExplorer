# Graph Report - .  (2026-12-02)

## Corpus Check
- Large corpus: 690 files · ~701 433 words. Semantic extraction will be expensive (many Claude tokens). Consider running on a subfolder, or use --no-semantic to run AST-only.

## Summary
- 18254 nodes · 49752 edges · 755 communities detected
- Extraction: 100% EXTRACTED · 0% INFERRED · 0% AMBIGUOUS · INFERRED: 203 edges (avg confidence: 0.91)
- Token cost: 0 input · 0 output
- Edge kinds: references: 22940 · contains: 12446 · calls: 7994 · method: 3520 · declares: 596 · compiles: 414 · inherits: 303 · conceptually_related_to: 219 · imports: 149 · sets_property: 115 · inherits_or_implements: 104 · compile_update: 97 · cites: 95 · compile_include: 90 · design_time_dependency: 87 · content_include: 68 · evaluates_to: 64 · matches_item: 52 · embeddedresource_update: 46 · references_assembly: 43 · inherits_build_settings: 36 · uses_central_package_version: 35 · uses_condition: 35 · declares_item_rule: 24 · none_include: 24 · pins_version: 24 · version_of: 24 · embeds_resource: 21 · compile_remove: 16 · uses_sdk: 15 · references_project: 13 · embeddedresource_include: 11 · uses_package: 10 · applies_attribute: 9 · exposes_internals_to: 4 · declares_target: 2 · imports_from: 2 · loads_assembly_from: 2 · reads_input: 2 · sets_runtime_option: 1


## Input Scope
- Requested: auto
- Resolved: committed (source: default-auto)
- Included files: 690 · Candidates: 809
- Excluded: 637 untracked · 25576 ignored · 1 sensitive · 0 missing committed
- Recommendation: Use --scope all or graphify.yaml inputs.corpus for a knowledge-base folder.

## Graph Freshness
- Built from Git commit: `0cb5caf`
- Compare this hash to `git rev-parse HEAD` before trusting freshness-sensitive graph output.
## God Nodes (most connected - your core abstractions)
1. `ServiceBusExplorer.Forms.MainForm` - 930 edges
2. `ServiceBusExplorer.ServiceBusHelper` - 502 edges
3. `ServiceBusExplorer.Controls.HandleNotificationHubControl` - 465 edges
4. `ServiceBusExplorer.Controls.HandleQueueControl` - 430 edges
5. `ServiceBusExplorer.Controls.TestTopicControl` - 374 edges
6. `ServiceBusExplorer.Controls.TestQueueControl` - 373 edges
7. `MainForm.InitializeComponent()` - 368 edges
8. `ServiceBusExplorer.Controls.HandleSubscriptionControl` - 357 edges
9. `ServiceBusExplorer.Controls.ListenerControl` - 277 edges
10. `Service Bus Explorer illustrated manual` - 276 edges

## Surprising Connections (you probably didn't know these)
- `Service Bus Explorer illustrated manual` --references--> `Pick an account or use another account for Microsoft Azure sign-in`  [EXTRACTED]
  docs/documentation.md → media/entra/entra-account-picker-redacted.png
- `Service Bus Explorer illustrated manual` --references--> `Choose Entra or shared access signature authentication for Service Bus`  [EXTRACTED]
  docs/documentation.md → media/entra/entra-auth-dropdown.png
- `Service Bus Explorer illustrated manual` --references--> `Service Bus namespace dialog with Entra selected and entity path`  [EXTRACTED]
  docs/documentation.md → media/entra/entra-connect-dialog.png
- `Service Bus Explorer illustrated manual` --references--> `Connected namespace dashboard and entity tree with identifiers obscured`  [EXTRACTED]
  docs/documentation.md → media/entra/entra-connected-dashboard-redacted.png
- `Service Bus Explorer illustrated manual` --references--> `File menu distinguishes Connect, Event Grid, saved connections and partial Entra logout`  [EXTRACTED]
  docs/documentation.md → media/entra/entra-menu-path.png

## Communities

### Community 0 - "Main Window Commands and Menus"
Cohesion: 0.02
Nodes (314): MainForm.aboutToolStripMenuItem, MainForm.AddRule, MainForm.addRuleMenuItem1, MainForm.addRuleMenuItem2, MainForm.addSubscriptionMenuItem1, MainForm.addSubscriptionMenuItem2, MainForm.allMessagesToolStripMenuItem1, MainForm.allMessagesToolStripMenuItem2 (+306 more)

### Community 1 - "Notification Hub Management Panel"
Cohesion: 0.02
Nodes (256): HandleNotificationHubControl.ApnsCertificateThumbprintTooltip, HandleNotificationHubControl.apnsPayload, HandleNotificationHubControl.appleAdditionalHeadersTabControl, HandleNotificationHubControl.appleAdditionalHeadersTabControl_DrawItem(object, DrawItemEventArgs), HandleNotificationHubControl.appleHeadersBindingSource, HandleNotificationHubControl.appleHeadersDataGridView, HandleNotificationHubControl.appleHeadersDataGridView_DataError(object, DataGridViewDataErrorEventArgs), HandleNotificationHubControl.appleLowerSplitContainer (+248 more)

### Community 2 - "Namespace Tree Entity Actions"
Cohesion: 0.02
Nodes (234): ServiceBusHelper.AttemptToReadByteArrayBody(BrokeredMessage, bool), HandleEventHubControl.authorizationRulesDataGridView_RowEnter(object, DataGridViewCellEventArgs), ServiceBusHelper.BrokeredMessageCannotBeNull, ServiceBusHelper.BrokeredMessageGenerators, ServiceBusHelper.brokeredMessageList, ServiceBusHelper.CancellationTokenSourceCannotBeNull, ServiceBusHelper.ChinaServiceBusPostfix, ServiceBusExplorer.Utilities.Helpers.CircularList<T> (+226 more)

### Community 3 - "Queue Configuration Editor"
Cohesion: 0.03
Nodes (209): EntityType.All, MainForm.AllEntities, MainForm.ApplyColor(TreeNode), MainForm.AzureIconIndex, MainForm.BulkPurge(TreeNode, PurgeStrategies), MainForm.changeStatusEntity_Click(object, EventArgs), MainForm.ChangeStatusEventHubMenuItem, MainForm.ChangeStatusSubscriptionMenuItem (+201 more)

### Community 4 - "Messaging Connection and Management"
Cohesion: 0.02
Nodes (201): HandleQueueControl.AccessedAt, HandleQueueControl.authorizationRulesDataGridView, HandleQueueControl.authorizationRulesDataGridView_CellContentClick(object, DataGridViewCellEventArgs), HandleQueueControl.authorizationRulesDataGridView_DataError(object, DataGridViewDataErrorEventArgs), HandleQueueControl.authorizationRulesDataGridView_RowEnter(object, DataGridViewCellEventArgs), HandleQueueControl.AutoDeleteOnIdleTooltip, HandleQueueControl.bindingSessions, HandleQueueControl.btnChangeStatus_Click(object, EventArgs) (+193 more)

### Community 5 - "Event Hub Load Testing"
Cohesion: 0.03
Nodes (176): TestEventHubControl.actionCount, TestEventHubControl.bindingSource, TestEventHubControl.btnCancel, TestEventHubControl.btnClearFiles_Click(object, EventArgs), TestEventHubControl.btnClearFiles, TestEventHubControl.btnOpenFile_Click(object, EventArgs), TestEventHubControl.btnOpenFile, TestEventHubControl.btnSelectFiles (+168 more)

### Community 6 - "Application Options Dialog"
Cohesion: 0.03
Nodes (174): OptionForm.activeMessageCountThresholdDataGridViewTextBoxColumn, OptionForm.btnAddTenantId, OptionForm.btnAddTenantId_Click(object, EventArgs), OptionForm.btnCancel, OptionForm.btnCancel_Click(object, EventArgs), OptionForm.btnDeleteTenantId, OptionForm.btnOk, OptionForm.btnOk_Click(object, EventArgs) (+166 more)

### Community 7 - "Topic Configuration Editor"
Cohesion: 0.04
Nodes (160): HandleTopicControl.AccessedAt, TopicInfo.AccessedAt, HandleTopicControl.ActiveMessageCount, TopicInfo.Authorization, HandleTopicControl.authorizationRulesBindingSource, HandleTopicControl.authorizationRulesDataGridView, HandleTopicControl.authorizationRulesDataGridView_CellContentClick(object, DataGridViewCellEventArgs), HandleTopicControl.authorizationRulesDataGridView_DataError(object, DataGridViewDataErrorEventArgs) (+152 more)

### Community 8 - "Subscription Configuration Editor"
Cohesion: 0.02
Nodes (149): Authorization rules, Azure Relay, Brokered message generators, Event data inspectors, Event Hub metrics, Event Hubs checkpoints, EventProcessorCheckpointManager, HandlePartitionControl (+141 more)

### Community 9 - "Illustrated Messaging Operations Manual"
Cohesion: 0.03
Nodes (147): HandleSubscriptionControl.authorizationRulesBindingSource, HandleSubscriptionControl.AutoDeleteOnIdleTooltip, HandleSubscriptionControl.btnCancelUpdate, HandleSubscriptionControl.btnChangeStatus, HandleSubscriptionControl.btnChangeStatus_Click(object, EventArgs), HandleSubscriptionControl.btnCreateDelete, HandleSubscriptionControl.btnDeadletter, HandleSubscriptionControl.btnMessages (+139 more)

### Community 10 - "Partition Listener Monitoring"
Cohesion: 0.04
Nodes (143): PartitionListenerControl.AverageDurationTooltip, PartitionListenerControl.averageTimeScale, PartitionListenerControl.Bingo(string), PartitionListenerControl.btnClear, PartitionListenerControl.btnClose, PartitionListenerControl.button_MouseEnter(object, EventArgs), PartitionListenerControl.button_MouseLeave(object, EventArgs), PartitionListenerControl.cboAverageDuration (+135 more)

### Community 11 - "Common Library Build Inputs"
Cohesion: 0.03
Nodes (34): TimeSpanExtensions.IsMaxValue(TimeSpan), ServiceBusExplorer.Helpers.QueueDescriptionExtensions, ServiceBusExplorer.Helpers.TimeSpanExtensions, src/Common/, src/Common/Abstractions/, src/Common/Entities/, src/Common/Helpers/, src/Common/Pilot/ (+26 more)

### Community 12 - "Namespace Connection Dialog"
Cohesion: 0.05
Nodes (137): ConnectForm.AuthenticationModeLabel, ConnectForm.AuthenticationModeTooltip, ConnectForm.btnCancel, ConnectForm.btnCancel_Click(object, EventArgs), ConnectForm.btnClearQueueFilterExpression, ConnectForm.btnClearQueueFilterExpression_Click(object, EventArgs), ConnectForm.btnClearSubscriptionFilterExpression, ConnectForm.btnClearSubscriptionFilterExpression_Click(object, EventArgs) (+129 more)

### Community 13 - "Messaging Workflow Screenshots"
Cohesion: 0.02
Nodes (137): docs/img/, About dialog identifies Service Bus Explorer 2.0.0, Query all relay metrics at five-minute granularity, Notification hub authorization rule list shows policy rights, Queue authorization rules grant manage, send and listen rights, Queue auto-delete-on-idle duration fields, Consumer group partition table and Partitions button, Connect to a Service Bus namespace with a connection string (+129 more)

### Community 14 - "Relay Service Load Testing"
Cohesion: 0.05
Nodes (123): EventHubBatchRetryTests.FailingProducer.Acknowledged, PartitionInspectorTests.Inspector.AfterReceiveMessage(EventDataEnvelope), IEventDataInspector.AfterReceiveMessage(EventDataEnvelope), ZipEventDataInspector.AfterReceiveMessage(EventDataEnvelope), DeflateEventDataInspector.AfterReceiveMessage(EventDataEnvelope), LogEventDataInspector.AfterReceiveMessage(EventDataEnvelope), EventHubBatchRetryTests.FailingProducer.Attempts, PartitionInspectorTests.Inspector.BeforeSendMessage(EventDataEnvelope) (+115 more)

### Community 15 - "Topic Test Form Layout"
Cohesion: 0.05
Nodes (125): QueueInfo.AccessedAt, HandleQueueControl.ActiveMessageCount, QueueInfo.Authorization, HandleQueueControl.authorizationRulesBindingSource, HandleQueueControl.AutoDeleteOnIdle, QueueInfo.AutoDeleteOnIdle, HandleQueueControl.bindingList_ListChanged(object, ListChangedEventArgs), HandleQueueControl.btnCancelUpdate (+117 more)

### Community 16 - "Queue Test Form Layout"
Cohesion: 0.04
Nodes (124): TestRelayControl.actionCount, TestRelayControl.binding, TestRelayControl.bindingPropertyGrid, TestRelayControl.bindingSource, TestRelayControl.bindingSplitContainer, TestRelayControl.bindingTreeView, TestRelayControl.bindingTreeView_NodeMouseClick(object, TreeNodeMouseClickEventArgs), TestRelayControl.btnCancel (+116 more)

### Community 17 - "Namespace Connection Profiles"
Cohesion: 0.03
Nodes (124): TestTopicControl.btnCancel, TestTopicControl.btnOpenFile, TestTopicControl.btnSelectFiles, TestTopicControl.btnStart, TestTopicControl.button_MouseEnter(object, EventArgs), TestTopicControl.button_MouseLeave(object, EventArgs), TestTopicControl.CalculateLastColumnWidth(), TestTopicControl.checkBoxAddMessageNumber (+116 more)

### Community 18 - "WinForms Control Designer Resources"
Cohesion: 0.05
Nodes (120): ServiceBusManagementClientTests.CaptureRequestPolicy.Address, ServiceBusNamespace.AuthMode, ServiceBusNamespace.AuthModeEntra, ServiceBusNamespace.BuildEntraConnectionString(string, string, TransportType, string), ServiceBusNamespaceEntraTests.BuildEntraConnectionString_EntityPathNoTenant_OmitsTenantId(), ServiceBusNamespaceEntraTests.BuildEntraConnectionString_MinimalFields_ProducesValidString(), ServiceBusNamespaceEntraTests.BuildEntraConnectionString_NetMessagingTransport_IncludesCorrectTransportType(), ServiceBusNamespaceEntraTests.BuildEntraConnectionString_WithEntityPath_IncludesEntityPath() (+112 more)

### Community 19 - "Event Grid Restore Dependencies"
Cohesion: 0.04
Nodes (116): TestQueueControl.btnCancel, TestQueueControl.btnOpenFile, TestQueueControl.btnSelectFiles, TestQueueControl.btnStart, TestQueueControl.button_MouseEnter(object, EventArgs), TestQueueControl.button_MouseLeave(object, EventArgs), TestQueueControl.CalculateLastColumnWidth(), TestQueueControl.checkBoxAddMessageNumber (+108 more)

### Community 20 - "Desktop Icons and Branding"
Cohesion: 0.04
Nodes (34): Designer Locked, Designer TrayHeight, Designer TrayLocation, Serialized designer object, System.Drawing.Bitmap, HandleEventGridSubscriptionControl.receiveEventInfo.ServiceColors, HandleQueueControl.pictFindDeadletter.Image, HandleQueueControl.pictFindMessages.Image (+26 more)

### Community 21 - "Session Readiness Tests"
Cohesion: 0.09
Nodes (102): .NETStandard,Version=v2.0 restore target, Azure.Core 1.32.0, Azure.Identity 1.3.0, Azure.Messaging.EventGrid 4.17.0-beta.1, Microsoft.Bcl.AsyncInterfaces 1.1.1, Microsoft.CSharp 4.5.0, Microsoft.Identity.Client 4.22.0, Microsoft.Identity.Client.Extensions.Msal 2.16.5 (+94 more)

### Community 22 - "Service Bus SDK Migration"
Cohesion: 0.05
Nodes (98): SessionReadinessTests.FailedSession.Abandoned, SessionReadinessTests.FailedSession.AbandonMessageAsync(ServiceBusReceivedMessage, IDictionary<string, object>, CancellationToken), SessionReadinessTests.PartialClient.AcceptNextSessionAsync(string, ServiceBusSessionReceiverOptions, CancellationToken), SessionReadinessTests.Client.AcceptNextSessionAsync(string, ServiceBusSessionReceiverOptions, CancellationToken), SessionReadinessTests.BatchClient.AcceptNextSessionAsync(string, ServiceBusSessionReceiverOptions, CancellationToken), SessionReadinessTests.PartialClient.accepts, SessionReadinessTests.Client.Accepts, SessionReadinessTests.BatchClient.AcceptSessionAsync(string, string, ServiceBusSessionReceiverOptions, CancellationToken) (+90 more)

### Community 23 - "Theme Selection Regression Tests"
Cohesion: 0.04
Nodes (101): AMQP, Azure.Messaging.EventHubs, Azure.Messaging.ServiceBus, Azure Resource Manager, Azure SDK administration API 2021-05, Azure Service Bus, BrokeredMessage, Checkpoint flush (+93 more)

### Community 24 - "Message Editing and Submission"
Cohesion: 0.09
Nodes (99): ThemeReviewTests.ActiveLinks_UseTheNormalHighContrastBackgroundColorPairAndRestore(), ThemeManagerTests.AllApplicationForms_UseSharedThemedBase(), ThemeReviewTests.ThemeCountingPanel.Applications, ThemeReviewTests.Apply_KeepsTheThemeLockedWhileChangingInheritedParentColors(), ThemeReviewTests.ThemeCountingPanel.ApplyTheme(), ThemeReviewTests.AssertBrandAppearance(Control, PictureBox, Color, Color), OptionFormThemeTests.AssertContainersAndButtonsFit(OptionForm, TabPage), ThemeReviewTests.AssertLogoTint(PictureBox, Color) (+91 more)

### Community 25 - "Event Hub Configuration Editor"
Cohesion: 0.04
Nodes (97): src/ServiceBusExplorer/Icons/, src/ServiceBusExplorer/Images/, Green circular add icon, Red circular add image, Green plus icon (AddBlue), Application window with gear, Green right arrow, Waving blue Windows flag (+89 more)

### Community 26 - "WinForms Dialog Resources"
Cohesion: 0.06
Nodes (96): MessageForm.bindingSource, MessageForm.brokeredMessage, MessageForm.brokeredMessages, MessageForm.btnClose, MessageForm.btnClose_Click(object, EventArgs), MessageForm.btnSave, MessageForm.btnSave_Click(object, EventArgs), MessageForm.btnSubmit (+88 more)

### Community 27 - "Main Window Entity Views"
Cohesion: 0.05
Nodes (95): HandleEventHubControl.authorizationRulesBindingSource, HandleEventHubControl.authorizationRulesDataGridView, HandleEventHubControl.authorizationRulesDataGridView_CellContentClick(object, DataGridViewCellEventArgs), HandleEventHubControl.authorizationRulesDataGridView_DataError(object, DataGridViewDataErrorEventArgs), HandleEventHubControl.authorizationRulesDataGridView_Resize(object, EventArgs), HandleEventHubControl.authorizationRulesDataGridView_RowsAdded(object, DataGridViewRowsAddedEventArgs), HandleEventHubControl.authorizationRulesDataGridView_RowsRemoved(object, DataGridViewRowsRemovedEventArgs), HandleEventHubControl.bindingList_ListChanged(object, ListChangedEventArgs) (+87 more)

### Community 28 - "Control Theme Rendering"
Cohesion: 0.06
Nodes (94): MainForm.argumentName, MainForm.argumentValue, MainForm.BrokeredMessageGenerators, MainForm.BrokeredMessageInspectors, MainForm.bulkPurgeAllMessagesToolStripMenuItem_Click(object, EventArgs), MainForm.bulkPurgeDeadletterQueueMessagesToolStripMenuItem_Click(object, EventArgs), MainForm.bulkPurgeMessagesToolStripMenuItem_Click(object, EventArgs), MainForm.changeStatusQueue_Click(object, ToolStripItemClickedEventArgs) (+86 more)

### Community 29 - "Relay Configuration Editor"
Cohesion: 0.07
Nodes (91): ThemeManager.ApplicationExit(object, EventArgs), ThemeSnapshot.Applied, ThemeManager.Apply(Control), ThemeManager.ApplyEditorStyles(FastColoredTextBox), ThemeManager.ApplyHeaderBrandLogo(PictureBox), ThemeManager.ApplyItems(ToolStrip), ThemeManager.ApplyRegisteredRoot(Control), IThemeAware.ApplyTheme() (+83 more)

### Community 30 - "Dual Configuration File Tests"
Cohesion: 0.05
Nodes (92): HandleRelayControl.AuthorizationPage, HandleRelayControl.authorizationRulesBindingSource, HandleRelayControl.authorizationRulesDataGridView_CellContentClick(object, DataGridViewCellEventArgs), HandleRelayControl.authorizationRulesDataGridView_DataError(object, DataGridViewDataErrorEventArgs), HandleRelayControl.authorizationRulesDataGridView, HandleRelayControl.authorizationRulesDataGridView_Resize(object, EventArgs), HandleRelayControl.authorizationRulesDataGridView_RowEnter(object, DataGridViewCellEventArgs), HandleRelayControl.authorizationRulesDataGridView_RowsAdded(object, DataGridViewRowsAddedEventArgs) (+84 more)

### Community 31 - "Queue Creation and Updates"
Cohesion: 0.07
Nodes (90): ConfigFileUse.AccessApplicationConfig, ConfigFileUse.AccessUserConfig, TwoFilesConfigurationTests.AnotherShark, XmlLinqExtensions.AquireElement(XContainer, string, bool), ConfigFileUse.BothConfig, ServiceBusExplorer.Helpers.ConfigFileUse, TwoFilesConfigurationTests.configFileUses, Crustacean.Crab (+82 more)

### Community 32 - "Windows Notification XML Templates"
Cohesion: 0.04
Nodes (28): Designer UserAddedColumn, System.Drawing.Icon, ChangeQueueStatusForm.$this.Icon, ChangeStatusForm.pictureBox1.Image, ChangeStatusForm.$this.Icon, CollectionEditorForm.$this.Icon, ConnectForm.$this.Icon, CreateEventGridSubscriptionForm.$this.Icon (+20 more)

### Community 33 - "Regression and Acceptance Scenarios"
Cohesion: 0.06
Nodes (89): HandleSubscriptionControl.AccessedAt, SubscriptionInfo.AccessedAt, HandleSubscriptionControl.ActiveMessageCount, SubscriptionInfo.AutoDeleteOnIdle, HandleSubscriptionControl.AutoDeleteOnIdle, HandleSubscriptionControl.btnCancelUpdate_Click(object, EventArgs), HandleSubscriptionControl.btnCreateDelete_Click(object, EventArgs), HandleSubscriptionControl.btnOpenActionForm (+81 more)

### Community 34 - "Desktop Messaging Connection"
Cohesion: 0.04
Nodes (89): WindowsNotificationXmlBuilder.Create(string, params string[]), WindowsNotificationXmlBuilder.CreateBadgeXml(string), WindowsNotificationXmlBuilder.CreateTileSquareBlockXml(string, string), WindowsNotificationXmlBuilder.CreateTileSquareImageXml(string), WindowsNotificationXmlBuilder.CreateTileSquareImageXml(string, string), WindowsNotificationXmlBuilder.CreateTileSquarePeekImageAndText01Xml(string, string, string, string, string, string), WindowsNotificationXmlBuilder.CreateTileSquarePeekImageAndText01Xml(string, string, string, string, string), WindowsNotificationXmlBuilder.CreateTileSquarePeekImageAndText02Xml(string, string, string, string) (+81 more)

### Community 35 - "Message Listener Monitoring"
Cohesion: 0.03
Nodes (87): Copy Body, Dashboard, EntityPath, EventHubBatchRetryTests, EventHubCheckpointBatchTests, EventHubCheckpointPersistenceTests, EventHubClientCleanupTests, EventHubConnectionValidationTests (+79 more)

### Community 36 - "Consumer Group Administration"
Cohesion: 0.07
Nodes (87): MainForm.activeAction, MainForm.AddReceiveActions(ToolStripItemCollection), MainForm.AddTopicNodes(TreeNode), DesktopServiceBusConnection.administration, DesktopServiceBusConnection.BrowseSessionsAsync(string, string, CancellationToken), MainForm.BrowseSessionsAsync(CancellationToken), MainForm.clearFilterButton, MainForm.clearFilterButton_Click(object, EventArgs) (+79 more)

### Community 37 - "Namespace and Application Preferences"
Cohesion: 0.05
Nodes (85): ListenerControl.AutoCompleteTooltip, ListenerControl.AutoRenewTimeoutTooltip, ListenerControl.AverageDurationTooltip, ListenerControl.averageTimeScale, ListenerControl.blockingCollection, ListenerControl.button_MouseEnter(object, EventArgs), ListenerControl.button_MouseLeave(object, EventArgs), ListenerControl.CalculateLastColumnWidth(object) (+77 more)

### Community 38 - "Custom Trackbar Rendering"
Cohesion: 0.06
Nodes (82): HandleConsumerGroupControl.btnCancelUpdate, HandleConsumerGroupControl.btnCancelUpdate_Click(object, EventArgs), HandleConsumerGroupControl.btnCreateDelete, HandleConsumerGroupControl.btnCreateDelete_Click(object, EventArgs), HandleConsumerGroupControl.btnGetPartitions_Click(object, EventArgs), HandleConsumerGroupControl.btnGetPartitions, HandleConsumerGroupControl.btnRefresh, HandleConsumerGroupControl.btnRefresh_Click(object, EventArgs) (+74 more)

### Community 39 - "Shared Build and Package Settings"
Cohesion: 0.10
Nodes (81): StoredConnectivityMode.AutoDetect, MainSettings.ConnectivityMode, MainSettings.DefaultLabel, MainSettings.EncodingType, MainSettings.EntraSystemBrowserOnly, MainSettings.EntraTenantIds, MainForm.EntraTenantIds, MainSettings.Equals(object) (+73 more)

### Community 40 - "Subscription Creation and Updates"
Cohesion: 0.07
Nodes (80): CustomTrackBar.AutoSize, CustomTrackBar.autoSize, CustomTrackBar.borderColor, CustomTrackBar.BorderColor, CustomTrackBar.borderStyle, CustomTrackBar.BorderStyle, ServiceBusExplorer.Controls.BrushStyle, CustomTrackBar.brushStyle (+72 more)

### Community 41 - "Framework Test Project"
Cohesion: 0.04
Nodes (42): ServiceBusExplorer.UIHelpers.DataGridViewDeleteButtonCell, DataGridViewDeleteButtonCell.Paint(Graphics, Rectangle, Rectangle, int, DataGridViewElementStates, object, object, string, DataGridViewCellStyle, DataGridViewAdvancedBorderStyle, DataGridViewPaintParts), src/ServiceBusExplorer/UIHelpers/, Red circular delete cross, Orange square delete button, Gray square delete button, Small blue circular delete cross, Small red circular delete cross (+34 more)

### Community 42 - "Queue Message Filtering"
Cohesion: 0.06
Nodes (77): HandleSubscriptionControl.AllFilesFilter, HandleSubscriptionControl.brokeredMessage, HandleSubscriptionControl.CreateFileName(), HandleSubscriptionControl.CreateFileNameAutoRecognize(), HandleSubscriptionControl.currentDeadletterMessageRowIndex, HandleSubscriptionControl.currentMessageRowIndex, HandleSubscriptionControl.deadletterBindingList, HandleSubscriptionControl.deadletterBindingSource (+69 more)

### Community 43 - "Desktop Application Build Inputs"
Cohesion: 0.05
Nodes (77): HandleNotificationHubControl.apnsCredentialCertificateKey, HandleNotificationHubControl.apnsCredentialCertificatePath, HandleNotificationHubControl.AppleNativeNotificationPage, HandleNotificationHubControl.ApplyFcmCredentials(NotificationHubDescription, FcmV1Credential, bool, bool), HandleNotificationHubControl.authorizationRulesBindingSource, HandleNotificationHubControl.authorizationRulesDataGridView_CellContentClick(object, DataGridViewCellEventArgs), HandleNotificationHubControl.authorizationRulesDataGridView, HandleNotificationHubControl.authorizationRulesDataGridView_Resize(object, EventArgs) (+69 more)

### Community 44 - "Hub and Registration Operations"
Cohesion: 0.06
Nodes (77): HandleQueueControl.authorizationRulesDataGridView_Resize(object, EventArgs?), HandleQueueControl.authorizationRulesDataGridView_RowsAdded(object, DataGridViewRowsAddedEventArgs), HandleQueueControl.authorizationRulesDataGridView_RowsRemoved(object, DataGridViewRowsRemovedEventArgs), DateTimeRangeForm.btnCancel_Click(object, EventArgs), DateTimeRangeForm.btnOk_Click(object, EventArgs), DateTimeRangeForm.button_MouseEnter(object, EventArgs), DateTimeRangeForm.button_MouseLeave(object, EventArgs), HandleQueueControl.CalculateLastColumnWidth(object) (+69 more)

### Community 45 - "Application and User Configuration"
Cohesion: 0.04
Nodes (26): ReSharper CodeInspection / CSharpLanguageProject / LanguageLevel, ServiceBusExplorer.Tests.Helpers.AdministrationApiVersionTests, ServiceBusExplorer.Tests.AssemblyVersionShould, AssemblyVersionShould.BeSameAsSetInProject(), ServiceBusExplorer.Tests.Helpers.CheckpointFileCollection, ServiceBusExplorer.Tests.Helpers.ConfigurationFileCollection, ServiceBusExplorer.Tests.Forms.ConnectionSettingsPublicationCollection, AssemblyVersionShould.CSharpProjectExtension (+18 more)

### Community 46 - "Subscription Rule Editor"
Cohesion: 0.09
Nodes (76): Constants.ActiveMessages, TwoFilesConfiguration.AddEntryToDictionarySection(string, string, string), ConfigurationHelper.AddServiceBusNamespace(ConfigFileUse, string, string, WriteToLogDelegate), OptionForm.ApplicationConfigFileIndex, TwoFilesConfiguration.applicationConfiguration, TwoFilesConfiguration.ApplicationFilePath, TwoFilesConfiguration.AquireConfigFileUseValue(), TwoFilesConfiguration.AquireSectionInAppropriateConfigFile(string) (+68 more)

### Community 47 - "Settings Persistence and Defaults"
Cohesion: 0.07
Nodes (75): HandleRuleControl.AddText, HandleRuleControl.authorizationRulesDataGridView, HandleRuleControl.authorizationRulesDataGridView_Resize(object, EventArgs), HandleRuleControl.authorizationRulesDataGridView_RowsAdded(object, DataGridViewRowsAddedEventArgs), HandleRuleControl.authorizationRulesDataGridView_RowsRemoved(object, DataGridViewRowsRemovedEventArgs), HandleRuleControl.btnCancel, HandleRuleControl.btnCancel_Click(object, EventArgs), HandleRuleControl.btnCreateDelete (+67 more)

### Community 48 - "Messaging Data Plane Compatibility"
Cohesion: 0.10
Nodes (75): ConfigurationParameters.ConfigurationConfigFileParameter, ServiceBusExplorer.Helpers.ConfigurationParameters, ConfigurationParameters.ConnectivityMode, MainSettingsThemeTests.Constructor_DefaultsToFollowOperatingSystem(), MainSettingsThemeTests.CreateUserConfigFilePath(), ConfigurationParameters.DebugFlagParameter, MainSettingsThemeTests.DeleteUserConfigFilePath(string), MainSettings.DisableAccidentalDeletionPrevention (+67 more)

### Community 49 - "Pilot Desktop Build Inputs"
Cohesion: 0.07
Nodes (70): ServiceBusDataPlaneCompatibilityTests.AbsentAmqpDeliveryCountUsesItsDefault(), ServiceBusDataPlaneCompatibilityTests.StringInspector.AfterReceiveMessage(BrokeredMessage), ServiceBusDataPlaneCompatibilityTests.TransactionalOperation.Applied, ServiceBusDataPlaneCompatibilityTests.TransactionalOperation.ApplyAsync(), ServiceBusDataPlaneCompatibilityTests.AsyncSendAndSettlementHonorCommitChoice(bool, bool), ServiceBusDataPlaneCompatibilityTests.Receiver.Batch, ServiceBusDataPlaneCompatibilityTests.Sender.batches, ServiceBusDataPlaneCompatibilityTests.StringInspector.BeforeSendMessage(BrokeredMessage) (+62 more)

### Community 50 - "Dead Letter Settlement and Recovery"
Cohesion: 0.07
Nodes (25): Pilot WCF configuration removal, AboutForm.$this.BackgroundImage, AboutForm.$this.Icon, ParameterForm.$this.Icon, TextForm.$this.Icon, src/ServiceBusExplorer/Pilot/, src/ServiceBusExplorer/UIHelpers/Theming/, Exists('$(MSBuildThisFileDirectory)ServiceEditors.props') (+17 more)

### Community 51 - "Topic Test Execution"
Cohesion: 0.07
Nodes (71): ServiceBusReceiverReadinessTests.FailingReceiver.Abandoned, ServiceBusReceiverReadinessTests.FailingReceiver.AbandonMessageAsync(ServiceBusReceivedMessage, IDictionary<string, object>, CancellationToken), ServiceBusReceiverReadinessTests.Reader.Calls, ServiceBusReceiverReadinessTests.FailingReceiver.calls, DeadLetterMessageHandler.CleanupAsync(Func<Task>), ServiceBusReceiverReadinessTests.Handler.client, ServiceBusReceiverReadinessTests.Handler.ClientCreated, ServiceBusReceiverReadinessTests.FailingReceiver.CompleteMessageAsync(ServiceBusReceivedMessage, CancellationToken) (+63 more)

### Community 52 - "Queue Message Inspection"
Cohesion: 0.05
Nodes (72): TestTopicControl.actionCount, TestTopicControl.BeginWorkerRegistration(), TestTopicControl.bindingSource, TestTopicControl.blockingCollection, TestTopicControl.brokeredMessageGenerator, TestTopicControl.btnCancel_Click(object, EventArgs), TestTopicControl.btnStart_Click(object, EventArgs), TestTopicControl.CancelActions() (+64 more)

### Community 53 - "Entra Sign-In Integration Tests"
Cohesion: 0.03
Nodes (1): ServiceBusExplorer

### Community 54 - "Notification Registration and Delivery"
Cohesion: 0.06
Nodes (69): ReceiveModeForm.All, IBrokeredMessageInspector.BeforeSendMessage(BrokeredMessage), ServiceBusHelper.BrokeredMessageInspectors, HandleSubscriptionControl.btnDeadletter_Click(object, EventArgs), HandleQueueControl.btnDeadletter_Click(object, EventArgs), HandleQueueControl.btnMessages_Click(object, EventArgs), HandleSubscriptionControl.btnMessages_Click(object, EventArgs), HandleQueueControl.btnRefresh_Click(object, EventArgs) (+61 more)

### Community 55 - "Getting Started and Connection Guides"
Cohesion: 0.14
Nodes (69): NumericTextBox.AllowDecimal, NumericTextBox.AllowNegative, NumericTextBox.AllowSpace, Grouper.BackColor, Grouper.BackgroundColor, Grouper.BackgroundGradientColor, Grouper.BackgroundGradientMode, Grouper.GroupBoxGradientMode.BackwardDiagonal (+61 more)

### Community 56 - "AMQP Message Body Conversion"
Cohesion: 0.07
Nodes (68): NotificationInfo.ApnsHeaders, NotificationInfo.ApnsTags, HandleNotificationHubControl.BodyTemplate, HandleNotificationHubControl.btnCreateRegistration_Click(object, EventArgs), HandleNotificationHubControl.btnSend_Click(object, EventArgs), NotificationInfo.NotificationInfo(), RegistrationInfo.RegistrationInfo(), HandleNotificationHubControl.ChannelUri (+60 more)

### Community 57 - "Event Processor Checkpoint Persistence"
Cohesion: 0.05
Nodes (68): AutoRest, Azure Event Grid V2, CloudEvents, Conditional Access, Event Grid, Scoop, System browser sign-in, Web Account Manager (+60 more)

### Community 58 - "Release and Compatibility Scripts"
Cohesion: 0.04
Nodes (1): TestQueueControl

### Community 59 - "Event Grid Tree Navigation"
Cohesion: 0.08
Nodes (67): ServiceBusAmqpBodyTests.CloningInspector.AfterReceiveMessage(BrokeredMessage), ServiceBusAmqpBodyTests.InPlaceInspector.AfterReceiveMessage(BrokeredMessage), Constants.AlwaysOmittedProperties, ServiceBusAmqpBodyTests.AssertBody(AmqpMessageBody, AmqpMessageBody), ReceivedMessageReplayTests.AValueThatTheNewCodecReencodesDifferentlyCanBeViewedButCannotSilentlyChange(), ReceivedMessageReplayTests.BatchPreparationFiltersRecoveryMetadataAndHonorsTheNewIdOption(bool), ServiceBusAmqpBodyTests.CloningInspector.BeforeSendMessage(BrokeredMessage), ServiceBusAmqpBodyTests.InPlaceInspector.BeforeSendMessage(BrokeredMessage) (+59 more)

### Community 60 - "Dynamic Property Grid Objects"
Cohesion: 0.06
Nodes (59): ServiceBusHelperEntraTests.StubInteractiveCredential.acquire, ServiceBusHelperEntraTests.AcquireTokenWithFallback_BrokerSucceeds_DoesNotUseFallback(), ServiceBusHelperEntraTests.AcquireTokenWithFallback_BrokerUnavailable_UsesFallbackAndRetriesBrokerNextTime(), ServiceBusHelperEntraTests.AcquireTokenWithFallback_UserCancelled_PropagatesWithoutFallback(), ServiceBusHelperEntraTests.AcquireTokenWithFallback_WrappedMsalServiceBrokerError_UsesFallback(), ServiceBusHelperEntraTests.AcquireWithFallback(Func<CancellationToken, ValueTask<AccessToken>>, Func<CancellationToken, ValueTask<AccessToken>>), ServiceBusHelperEntraTests.AuthenticationFailuresNeverFallBack(string), ServiceBusHelperEntraTests.ObservingTokenCredential.beforeToken (+51 more)

### Community 61 - "Queue Test Transaction Options"
Cohesion: 0.11
Nodes (66): PartitionCheckpoint.AdditionalProperties, EventProcessorCheckpointHelper.canWriteCheckpoints, EventHubCheckpointPersistenceTests.ChangedFileIsPreservedUntilReloaded(), EventProcessorCheckpointHelper.CheckpointAsync(string, string, string, Lease, string), EventProcessorCheckpointHelper.CheckpointAsync(string, string, string, PartitionCheckpoint, string), EventProcessorCheckpointInfo.ConsumerGroup, EventHubCheckpointPersistenceTests.EventHubCheckpointPersistenceTests(), EventHubCheckpointPersistenceTests.DashedNamesAndConsumerGroupsAreIndependentAfterRemoval() (+58 more)

### Community 62 - "Entity Import and Export"
Cohesion: 0.04
Nodes (61): Inspector.AfterReceiveMessage(BrokeredMessage), Inspector.BeforeSendMessage(BrokeredMessage), Generator.GenerateBrokeredMessageCollection(int, WriteToLogDelegate), Phase3Extensions.Generator, Phase3Extensions.Inspector, src/Phase3.CompatibilityFixture/, Add-in binary hash evidence, addin-hashes.json (+53 more)

### Community 63 - "Namespace Dashboard Metrics"
Cohesion: 0.06
Nodes (65): MainForm.CancelOperationsOnClose(), MainForm.CreateEventGridSubscription(EventGridSubscriptionWrapper), MainForm.CreateEventGridSubscriptionsNode(NamespaceTopicResource), MainForm.CreateEventGridTopic(), EventGridSubscriptionWrapper.EventGridSubscriptionWrapper(NamespaceTopicEventSubscriptionResource, NamespaceTopicResource), EventGridSubscriptionWrapper.EventGridSubscriptionWrapper(), NamespaceTopic.NamespaceTopic(), EventGridSubscriptionWrapper.EventGridSubscriptionWrapper(NamespaceTopicEventSubscriptionResource, NamespaceTopicResource, string) (+57 more)

### Community 64 - "Topic Test Transaction Options"
Cohesion: 0.08
Nodes (64): FcmTemplateRegistrationTests.BodyEdit_PersistsForBothFcmVersions(bool), CustomObject.CustomPropertyDescriptor.CanResetValue(object), CustomObject.CustomPropertyDescriptor.Category, HandleNotificationHubControl.cboMpnsNotificationTemplate, HandleNotificationHubControl.cboMpnsNotificationTemplate_SelectedIndexChanged(object, EventArgs), HandleNotificationHubControl.cboWnsNotificationTemplate, HandleNotificationHubControl.cboWnsNotificationTemplate_SelectedIndexChanged(object, EventArgs), CustomObject.CustomPropertyDescriptor.ComponentType (+56 more)

### Community 65 - "Messaging Library Project References"
Cohesion: 0.03
Nodes (65): TestQueueControl.bindingSource, TestQueueControl.cboBodyType, TestQueueControl.cboSenderInspector, TestQueueControl.checkBoxEnableReceiverLogging, TestQueueControl.checkBoxEnableReceiverLogging_CheckedChanged(object, EventArgs), TestQueueControl.checkBoxEnableSenderLogging, TestQueueControl.checkBoxEnableSenderLogging_CheckedChanged(object, EventArgs), TestQueueControl.checkBoxReceiverCommitTransaction (+57 more)

### Community 66 - "Event Data Envelopes and Sending"
Cohesion: 0.06
Nodes (65): ImportExportHelper.ClaimType, ImportExportHelper.ClaimValue, ImportExportHelper.ConfiguredSize, ImportExportHelper.ConsumerGroupDescriptionClass, ImportExportHelper.ConsumerGroupEntity, ImportExportHelper.ConsumerGroupEntityList, ImportExportHelper.CorrelationFilterProperties, ImportExportHelper.CorrelationFilterProperty (+57 more)

### Community 67 - "Gradient Group Box Controls"
Cohesion: 0.03
Nodes (1): HandleQueueControl

### Community 68 - "Connection Dialog Authentication Tests"
Cohesion: 0.09
Nodes (64): DashboardControl.DashboardRow.Active, DashboardControl.AddRow(string, string), DashboardControl.allRows, DashboardControl.ApplyFilter(string), DashboardControl.autoRefreshCheckBox, DashboardControl.AutoRefreshCheckBox_CheckedChanged(object, EventArgs), DashboardControl.autoRefreshTimer, DashboardControl.cellFont (+56 more)

### Community 69 - "Filter Expression Construction"
Cohesion: 0.03
Nodes (63): TestTopicControl.cboBodyType, TestTopicControl.cboSenderInspector, TestTopicControl.checkBoxEnableReceiverLogging, TestTopicControl.checkBoxEnableReceiverLogging_CheckedChanged(object, EventArgs), TestTopicControl.checkBoxEnableSenderLogging, TestTopicControl.checkBoxEnableSenderLogging_CheckedChanged(object, EventArgs), TestTopicControl.checkBoxReceiverCommitTransaction, TestTopicControl.checkBoxReceiverUseTransaction (+55 more)

### Community 70 - "Partition Listener Shutdown"
Cohesion: 0.05
Nodes (48): packageSourceMapping configuration, packageSources configuration, nuget.org wildcard package mapping, AddIns, Program.Main(string[]), Program, Program.Replay(string), AddIns.Verify(string) (+40 more)

### Community 71 - "Entity Selection Dialog"
Cohesion: 0.03
Nodes (1): HandleNotificationHubControl

### Community 72 - "Message Sending and Receiving"
Cohesion: 0.05
Nodes (43): CRLF with final newline, Four-space C# indentation, Two-space config indentation, Solution platform Any CPU, Solution platform x86, RelayWrapper.RelayWrapper(string, Uri), RelayWrapper.Name, ServiceBusExplorer.Relay.Helpers.RelayWrapper (+35 more)

### Community 73 - "Subscription Message Grid Actions"
Cohesion: 0.11
Nodes (58): ServiceBusHelper2.AdministrationClient, ServiceBusHelper2.AdministrationConnectionString, ServiceBusManagementClientTests.AmqpTransport(ServiceBusClient), ServiceBusManagementClientTests.AzureDataPlaneConnection_RetainsScopeAndUsesExplicitWireEndpoint(), CancelScheduledMessagesHelper.CancelScheduledMessages(ServiceBusHelper2, string, List<long>), ServiceBusExplorer.ServiceBus.Helpers.CancelScheduledMessagesHelper, CancelScheduledMessagesHelper.CancelScheduledMessageWithLog(ServiceBusSender, long, WriteToLogDelegate, CancelScheduledMessagesHelper.OperationStatus), ServiceBusHelper2.ConnectionString (+50 more)

### Community 74 - "Subscription Filters and Redrawing"
Cohesion: 0.08
Nodes (59): LogicalOperator.And, ExpressionBuilder<T>.AndOperator, ExpressionBuilder<T>.AndPattern, ExpressionBuilder<T>.ArgumentCannotBeNull, ExpressionBuilder<T>.ArgumentCannotBeNullOrEmpty, ExpressionBuilder<T>.CollectionCannotBeNullOrEmpty, Operator.Contains, ExpressionBuilder<T>.containsMethod (+51 more)

### Community 75 - "Message Properties and Templates"
Cohesion: 0.07
Nodes (59): PartitionListenerControl.AsyncTrackEventDataTask, PartitionListenerControl.BeginSequenceNumber, PartitionListenerControl.btnClose_Click(object, EventArgs), PartitionListenerControl.btnStart_Click(object, EventArgs), PartitionListenerControl.btnStart, PartitionListenerControl.cancellationTokenSource, ListenerShutdownCoordinator.CanClose, PartitionListenerControl.cboPartition_SelectedIndexChanged(object, EventArgs) (+51 more)

### Community 76 - "Service Bus Management Mapping"
Cohesion: 0.07
Nodes (59): SelectEntityForm.btnCancel, SelectEntityForm.btnCancel_Click(object, EventArgs), SelectEntityForm.btnClear_Click(object, EventArgs), SelectEntityForm.btnClear, SelectEntityForm.btnOk_Click(object, EventArgs), SelectEntityForm.btnOk, SelectEntityForm.button_MouseEnter(object, EventArgs), SelectEntityForm.button_MouseLeave(object, EventArgs) (+51 more)

### Community 77 - "Subscription Session Browsing"
Cohesion: 0.05
Nodes (31): BulkPurge(), bulkPurgeAllMessagesToolStripMenuItem_Click(), bulkPurgeDeadletterQueueMessagesToolStripMenuItem_Click(), bulkPurgeMessagesToolStripMenuItem_Click(), CancelOperationsOnClose(), changeStatusEntity_Click(), CloneItems(), ConnectAndPublishSettings() (+23 more)

### Community 78 - "Main Window Navigation State"
Cohesion: 0.07
Nodes (2): ServiceBusExplorer.NotificationHubs.Helpers, WindowsNotificationXmlBuilder

### Community 79 - "Build and Release Automation"
Cohesion: 0.15
Nodes (55): ConnectFormEntraTests.AcceptingDialogStagesFiltersWithoutChangingActiveFilters(), ConfigFileUse.ApplicationConfig, ConnectFormEntraTests.AuthModeSwitch_EntraToSas_HidesFields(), ConnectFormEntraTests.AuthModeSwitch_EntraToSas_ReenablesSelectedEntitiesPicker(), ConnectFormEntraTests.AuthModeSwitch_PlaceholderToEntra_SelectsManualConnection(bool), ConnectFormEntraTests.AuthModeSwitch_SasToEntra_ExtractsEndpointAndEntityPath(), ConnectFormEntraTests.AuthModeSwitch_SasToEntra_ForcesSelectedEntitiesToQueuesAndTopics(), ConnectFormEntraTests.AuthModeSwitch_SasToEntra_PreservesExistingEntityPath() (+47 more)

### Community 80 - "Event Grid Topic Clients"
Cohesion: 0.09
Nodes (57): MessagePropertyInfo.MessagePropertyInfo(), EventDataTemplate.CData, MessageAndPropertiesHelper.Content, EventDataTemplate.content, ServiceBusExplorer.Utilities.Helpers.ConversionHelper, ServiceBusExplorer.Tests.Helpers.ConversionHelperTests, ServiceBusHelper.CreateBrokeredMessageTemplate(string, string, string, string, string, string, string, string, string, string, string, string, bool, IEnumerable<MessagePropertyInfo>), ServiceBusHelper.CreateBrokeredMessageTemplate(Stream, string, string, string, string, string, string, string, string, string, string, string, IEnumerable<MessagePropertyInfo>) (+49 more)

### Community 81 - "Control Colors and Contrast"
Cohesion: 0.10
Nodes (56): ServiceBusManagementMapper.Apply(QueueDescription, QueueProperties), ServiceBusManagementMapper.Apply(SubscriptionDescription, SubscriptionProperties), ServiceBusManagementMapper.Apply(TopicDescription, TopicProperties), ServiceBusManagementMapperTests.Apply_RejectsChangedCreateOnlyPropertiesAndIdentity(), ServiceBusManagementMapperTests.Apply_UpdatesMutablePropertiesAndPreservesNativeMessageSize(), ServiceBusManagementMapper.CopyParameters(IDictionary<string, object>, IDictionary<string, object>), ServiceBusManagementMapperTests.CreateConversions_RejectUnsupportedLegacyFlagsAndAllowRules(), ServiceBusManagementMapperTests.CreateQueueProperties(string, bool, bool, bool, long) (+48 more)

### Community 82 - "Checkbox Combo Box"
Cohesion: 0.05
Nodes (54): MainForm.actionsToolStripMenuItem, EntraWindowOwners.activationOrder, MainForm.CloneItems(ToolStripItemCollection), TreeViewHelper.Compare(object, object), MainForm.components, TreeViewHelper.ConsumerGroupEntities, ContainerForm.ContainerForm(), MainForm.MainForm(string) (+46 more)

### Community 83 - "Header Panel Rendering"
Cohesion: 0.06
Nodes (54): actions/cache, actions/checkout, Chocolatey, Claude Code, Commit-keyed build cache, Dead-letter queue, Dependabot, FILE_VERSION test environment (+46 more)

### Community 84 - "Scoped Service Bus Clients"
Cohesion: 0.09
Nodes (50): Empty application configuration, EventGridLibrary.clients, EventGridLibrary.CreatePublishEvent(string, string, string), EventGridLibrary.TopicClients.createReceiver, EventGridLibrary.CreateReceiverClient(Uri, string, string, AzureKeyCredential), EventGridLibrary.CreateSenderClient(Uri, string, AzureKeyCredential), EventGridLibrary.CreateSubscriptionAsync(string, string, string, string, string, List<Dictionary<string, string>>, List<string>), EventGridLibrary.CreateTopicAsync(string, string, string) (+42 more)

### Community 85 - "FastColoredTextBox API Reference"
Cohesion: 0.04
Nodes (1): HandleSubscriptionControl

### Community 86 - "Queue Test Execution"
Cohesion: 0.14
Nodes (53): ThemePalette.Accent, ThemeManager.SemanticColor.Accent, ThemeManager.ApplyChart(Chart), ThemeManager.ApplyControl(Control), ThemeManager.ApplyGrid(DataGridView), ThemeManager.ApplyLink(LinkLabel), ThemeManager.ApplySpecialControl(Control), ThemeManager.ApplyStyle(DataGridViewCellStyle, Color) (+45 more)

### Community 87 - "Queue and Subscription Purging"
Cohesion: 0.12
Nodes (52): CheckBoxComboBoxItemList.Add(CheckBoxComboBoxItem), CheckBoxComboBoxItem.AddBindings(), CheckBoxComboBoxItemList.AddRange(IEnumerable<CheckBoxComboBoxItem>), CheckBoxComboBox.CheckBoxCheckedChanged, CheckBoxComboBoxItemList.CheckBoxCheckedChanged, CheckBoxComboBoxItem._CheckBoxComboBox, CheckBoxComboBoxItemList._CheckBoxComboBox, CheckBoxComboBoxListControl._CheckBoxComboBox (+44 more)

### Community 88 - "Windows Desktop Migration Pilot"
Cohesion: 0.09
Nodes (52): HeaderPanel.BorderColor, HeaderPanel.BorderStyle, HeaderPanel.CaptionBeginColor, HeaderPanel.CaptionEndColor, HeaderPanel.CaptionGradientDirection, HeaderPanel.CaptionHeight, HeaderPanel.CaptionPosition, HeaderPanel.CaptionText (+44 more)

### Community 89 - "Accidental Deletion Prevention"
Cohesion: 0.04
Nodes (51): FastColoredTextBox assembly, FastColoredTextBoxNS.AutocompleteItem, FastColoredTextBoxNS.AutocompleteMenu, FastColoredTextBoxNS.BaseBookmarks, FastColoredTextBoxNS.Bookmark, FastColoredTextBoxNS.Bookmarks, FastColoredTextBoxNS.BracketsHighlightStrategy, FastColoredTextBoxNS.Char (+43 more)

### Community 90 - "Management Enumeration and Filtering"
Cohesion: 0.06
Nodes (6): ListenerControl, pictFindMessages_Click(), RequiresSession(), ResubmitSelectedMessages(), ResubmitSelectedMessagesToAsync(), StartPilotQueueProcessorAsync()

### Community 91 - "Session Listener Lifecycle Tests"
Cohesion: 0.07
Nodes (51): TestQueueControl.actionCount, TestQueueControl.BeginWorkerRegistration(), TestQueueControl.btnStart_Click(object, EventArgs), TestQueueControl.chart, TestQueueControl.checkBoxReceiverEnableGraph, TestQueueControl.checkBoxReceiverEnableStatistics_CheckedChanged(object, EventArgs), TestQueueControl.checkBoxReceiverEnableStatistics, TestQueueControl.checkBoxSenderEnableGraph (+43 more)

### Community 92 - "Subscription Test Form Layout"
Cohesion: 0.08
Nodes (51): PurgeStrategies.All, HandleSubscriptionControl.btnPurgeDeadletterQueueMessages_Click(object, EventArgs), HandleSubscriptionControl.btnPurgeMessages_Click(object, EventArgs), TopicSubscriptionServiceBusPurger.CreateServiceBusReceiver(SubscriptionProperties, ServiceBusClient, bool), QueueServiceBusPurger.CreateServiceBusReceiver(QueueProperties, ServiceBusClient, bool), ServiceBusPurger<TEntity>.CreateServiceBusReceiver(TEntity, ServiceBusClient, bool), TopicSubscriptionServiceBusPurger.CreateServiceBusSessionReceiver(SubscriptionProperties, ServiceBusClient, bool), ServiceBusPurger<TEntity>.CreateServiceBusSessionReceiver(TEntity, ServiceBusClient, bool) (+43 more)

### Community 93 - "Application Resources and Assembly Metadata"
Cohesion: 0.05
Nodes (49): Queue p3-framework, Queue p3-framework-sessions, Queue p3-pilot, Queue p3-pilot-sessions, p3-framework-topic / p3-sub subscription, p3-pilot-topic / p3-sub subscription, Topic p3-framework-topic, Topic p3-pilot-topic (+41 more)

### Community 94 - "Event Grid Subscription Inspection"
Cohesion: 0.08
Nodes (50): DeleteForm.accidentalDeletionPreventionCheckControl, ServiceBusExplorer.Controls.AccidentalDeletionPreventionCheckControl, HandleNotificationHubControl.AuthorizationRuleDeleteMessage, HandleRelayControl.AuthorizationRuleDeleteMessage, HandleEventHubControl.AuthorizationRuleDeleteMessage, HandleTopicControl.AuthorizationRuleDeleteMessage, HandleQueueControl.AuthorizationRuleDeleteMessage, HandleRelayControl.authorizationRulesDataGridView_UserDeletingRow(object, DataGridViewRowCancelEventArgs) (+42 more)

### Community 95 - "Messaging Limits and Defaults"
Cohesion: 0.12
Nodes (48): ManagementEnumerationTests.EnumerationClient.Active, ManagementEnumerationTests.EnumerationClient.RuntimePages.AsPages(string, int?), ManagementEnumerationTests.Client(ManagementEnumerationTests.EnumerationClient), ServiceBusManagementFilter.Compare(int, string), ManagementEnumerationTests.CounterFailureDrainsPeersAndDoesNotStartLaterBatch(), ManagementEnumerationTests.EnumerationClient.RuntimePages.RuntimePages(ManagementEnumerationTests.EnumerationClient, string, CancellationToken), ManagementEnumerationTests.EnumerationClient.Delay, ManagementEnumerationTests.EarlyPathConditionPreservesBooleanAndQuotedStringSemantics(string, string, bool) (+40 more)

### Community 96 - "Notification Registration Editor"
Cohesion: 0.09
Nodes (45): SessionListenerLifecycleTests.FailedInspector.AfterReceiveMessage(BrokeredMessage), SessionListenerLifecycleTests.FailedInspector.BeforeSendMessage(BrokeredMessage), SessionListenerLifecycleTests.BrowsedStateUsesTheSelectedReadAndIgnoresStaleResults(bool), SessionListenerLifecycleTests.CallbackListener(List<string>), ServiceBusExplorer.Tests.Helpers.SessionListenerLifecycleTests.Client, SessionListenerLifecycleTests.Processor.CloseAsync(CancellationToken), SessionListenerLifecycleTests.ClosingDuringStartupWaitsBeforeDisposingTheClient(), SessionListenerLifecycleTests.ResubmitHelper.Completion (+37 more)

### Community 97 - "Container Window Log Commands"
Cohesion: 0.08
Nodes (49): TestSubscriptionControl.btnCancel, TestSubscriptionControl.btnStart, TestSubscriptionControl.button_MouseEnter(object, EventArgs), TestSubscriptionControl.button_MouseLeave(object, EventArgs), TestSubscriptionControl.checkBoxReceiverThinkTime, TestSubscriptionControl.checkBoxReceiverThinkTime_CheckedChanged(object, EventArgs), TestSubscriptionControl.components, TestSubscriptionControl.DrawTabControlTabs(TabControl, DrawItemEventArgs, ImageList) (+41 more)

### Community 98 - "Event Grid Subscription Creation"
Cohesion: 0.07
Nodes (35): WcfReplayTests.ChangeOnlyTheDestinationOfRecognizedSoap(bool, bool), WcfReplayTests.Connection, ServiceBusExplorer.Pilot.Tests.DesktopConfigurationTests, Phase3MessageFileTests.directory, Phase3MessageFileTests.Dispose(), WcfReplayTests.Endpoint, Phase3MessageFileTests.FrameworkTemplateReopensWithEditedMetadataAndExistingExtensionData(), Phase3MessageFileTests.FreshMessageAndJsonArraysAreReadable() (+27 more)

### Community 99 - "Custom Property Descriptors"
Cohesion: 0.04
Nodes (14): ExpandableObjectConverter, RegistrationInfo, ServiceBusExplorer.Helpers, INotifyPropertyChanged, PropertyDescriptor, CustomObject, CustomObjectConverter, CustomProperty (+6 more)

### Community 100 - "Notification Hub Access Policies"
Cohesion: 0.04
Nodes (1): OptionForm

### Community 101 - "Desktop Pilot Compatibility Tests"
Cohesion: 0.06
Nodes (1): ServiceBusHelperEntraTests

### Community 102 - "Queue Listener Control Layout"
Cohesion: 0.06
Nodes (36): Default application settings profile, HandleNotificationHubControl.imageList.ImageStream, AssemblyCompany, AssemblyCopyright, AssemblyDescription, AssemblyProduct, AssemblyTitle, ComVisible (+28 more)

### Community 103 - "Resizable Dropdown Popups"
Cohesion: 0.08
Nodes (40): HandleQueueControl.AllFilesFilter, HandleQueueControl.brokeredMessage, HandleQueueControl.CreateFileName(), HandleQueueControl.CreateFileNameAutoRecognize(), DictionaryPropertyGridAdapter<TKey, TValue>.DictionaryPropertyGridAdapter(IDictionary<TKey, TValue>, bool), HandleQueueControl.currentDeadletterMessageRowIndex, HandleQueueControl.currentMessageRowIndex, HandleQueueControl.currentTransferDeadletterMessageRowIndex (+32 more)

### Community 104 - "Event Data Message Editor"
Cohesion: 0.09
Nodes (48): HandleEventGridSubscriptionControl.btnAck, HandleEventGridSubscriptionControl.btnEventAction_Click(object, EventArgs), HandleEventGridSubscriptionControl.btnRej, HandleEventGridSubscriptionControl.btnRel, HandleEventGridSubscriptionControl.cloudEvent, HandleEventGridSubscriptionControl.components, HandleEventGridSubscriptionControl.ConfigureReadUserInterface(), HandleEventGridSubscriptionControl.HandleEventGridSubscriptionControl(WriteToLogDelegate, EventGridSubscriptionWrapper, EventGridLibrary) (+40 more)

### Community 105 - "Entity Creation Round Trips"
Cohesion: 0.04
Nodes (47): Constants.Anonymous, Constants.AutoDeleteOnIdleDefaultValue, ServiceBusExplorer.Helpers.Constants, Constants.ConstantsType, Constants.ContainerShortName, Constants.DebuggingLockDuration, Constants.DefaultAllowedTimeToLive, Constants.DefaultBatchFlushInterval (+39 more)

### Community 106 - "Notification Registration Lifetime Editing"
Cohesion: 0.07
Nodes (47): RegistrationForm.AppleRegistrationDescription, RegistrationForm.AppleTemplateRegistrationDescription, RegistrationForm.BodyTemplate, RegistrationForm.btnCancel, RegistrationForm.btnCancel_Click(object, EventArgs), RegistrationForm.btnOk_Click(object, EventArgs), RegistrationForm.btnOk, RegistrationForm.button_MouseEnter(object, EventArgs) (+39 more)

### Community 107 - "Queue Listener Startup and Drain"
Cohesion: 0.09
Nodes (46): ContainerForm.aboutToolStripMenuItem, ContainerForm.clearAllToolStripMenuItem, ContainerForm.clearLogToolStripMenuItem, ContainerForm.clearSelectedToolStripMenuItem, ContainerForm.components, ServiceBusExplorer.Forms.ContainerForm, ContainerForm.copyAllToolStripMenuItem, ContainerForm.copySelectedToolStripMenuItem (+38 more)

### Community 108 - "Listener Message Resubmission Tests"
Cohesion: 0.13
Nodes (45): CreateEventGridSubscriptionForm.addFilter_Click(object, EventArgs), CreateEventGridSubscriptionForm.boolList, CreateEventGridSubscriptionForm.btnAddNewFilter, CreateEventGridSubscriptionForm.btnCancel, CreateEventGridSubscriptionForm.btnCancel_Click(object, EventArgs), CreateEventGridSubscriptionForm.btnOk_Click(object, EventArgs), CreateEventGridSubscriptionForm.btnOk, CreateEventGridSubscriptionForm.comboBoxFilterOperator (+37 more)

### Community 109 - "Entity Metadata Text Editing"
Cohesion: 0.10
Nodes (45): CustomPropertyDescriptor.AllAttributes, CustomPropertyDescriptor.AttributeArray, ServiceBusExplorer.Helpers.AttributeList, CustomPropertyDescriptor.attributes, CustomPropertyDescriptor.Attributes, CustomPropertyDescriptor.CanResetValue(object), CustomPropertyDescriptor.colUIItem, CustomPropertyDescriptor.ComponentType (+37 more)

### Community 110 - "Dashboard Startup and Filtering"
Cohesion: 0.12
Nodes (45): NotificationHubAuthorizationRuleWrapper.AuthorizationRule, NotificationHubAuthorizationRuleWrapper.ClaimType, NotificationHubAuthorizationRuleWrapper.claimType, NotificationHubAuthorizationRuleWrapper.claimValue, NotificationHubAuthorizationRuleWrapper.ClaimValue, NotificationHubAuthorizationRuleWrapper.CreatedTime, NotificationHubReviewRegressionTests.CredentialImport_IdentifiesMissingFieldWithoutEchoingInput(), NotificationHubReviewRegressionTests.CredentialImport_ParsesServiceAccountWithMultilineTestKey() (+37 more)

### Community 111 - "Event Hub Partition Details"
Cohesion: 0.06
Nodes (1): TestEventHubControl

### Community 112 - "Desktop Message File Model"
Cohesion: 0.07
Nodes (44): ListenerControl.btnClear, ListenerControl.btnClose, ListenerControl.copyPartitionInformationToClipboardMenuItem, ListenerControl.ListenerControl(WriteToLogDelegate, Func<Task>, Action, ServiceBusHelper, ServiceBusEntityInfo), ListenerControl.encoder, ListenerControl.entityDescription, ListenerControl.entityInformationContextMenuStrip, ListenerControl.GetProcessorOptions(ServiceBusReceiveMode) (+36 more)

### Community 113 - "Popup Resize Hit Testing"
Cohesion: 0.10
Nodes (43): Popup.AcceptAlt, Popup.acceptAlt, Popup.AutoSize, Popup.childPopup, Popup.components, Popup.content, Popup.Content, Popup.Popup(Control) (+35 more)

### Community 114 - "Received Message Metadata Adapter"
Cohesion: 0.10
Nodes (43): EventDataForm.bindingSource, EventDataForm.btnClose, EventDataForm.btnClose_Click(object, EventArgs), EventDataForm.btnSave, EventDataForm.btnSave_Click(object, EventArgs), EventDataForm.button_MouseEnter(object, EventArgs), EventDataForm.button_MouseLeave(object, EventArgs), EventDataForm.CalculateLastColumnWidth() (+35 more)

### Community 115 - "Dark Menu Color Palette"
Cohesion: 0.11
Nodes (43): ServiceBusManagementClientTests.FakeAdministrationClient.BrokerSize, ServiceBusManagementClientTests.FakeAdministrationClient.CreatedSubscription, ServiceBusManagementClientTests.FakeAdministrationClient.CreatedTopic, ServiceBusManagementClientTests.FakeAdministrationClient.CreateQueueAsync(CreateQueueOptions, CancellationToken), ServiceBusManagementClientTests.FakeAdministrationClient.CreateRuleAsync(string, string, CreateRuleOptions, CancellationToken), ServiceBusManagementClientTests.FakeAdministrationClient.CreateSubscriptionAsync(CreateSubscriptionOptions, CreateRuleOptions, CancellationToken), ServiceBusManagementClientTests.FakeAdministrationClient.CreateSubscriptionAsync(CreateSubscriptionOptions, CancellationToken), ServiceBusManagementClientTests.FakeAdministrationClient.CreateTopicAsync(CreateTopicOptions, CancellationToken) (+35 more)

### Community 116 - "Framework Test Configuration"
Cohesion: 0.05
Nodes (10): EventGridLibrary, EventGridReceiverClient, EventGridSenderClient, EventGridLibraryTests, FakeEventGridReceiverClient, FakeEventGridSenderClient, FakeResponse, ServiceBusExplorer.Tests.Helpers (+2 more)

### Community 117 - "Animated About Dialog"
Cohesion: 0.13
Nodes (42): NotificationHubEditorReloadTests.AssertCleared(HandleNotificationHubControl, NotificationHubDescription), NotificationHubEditorReloadTests.AssigningNullTtlAgainDiscardsTypedText(), TimeSpanControl.components, NotificationHubEditorReloadTests.Create(NotificationHubDescription, List<string>), TimeSpanControl.TimeSpanControl(), TimeSpanControl.Days, TimeSpanControl.Dispose(bool), NotificationHubEditorReloadTests.Edit(HandleNotificationHubControl) (+34 more)

### Community 118 - "Management Queries and Renames"
Cohesion: 0.07
Nodes (42): ListenerControl.autoComplete, ListenerControl.btnStart, ListenerControl.btnStart_Click(object, EventArgs), ListenerControl.cancellationTokenSource, ListenerControl.CaptureSettlementPolicy(), ListenerControl.cboReceivedMode, ListenerControl.cboReceivedMode_SelectedIndexChanged(object, EventArgs), ListenerControl.cboReceiverInspector (+34 more)

### Community 119 - "Subscription Rule Administration"
Cohesion: 0.10
Nodes (42): HandleQueueControl.btnPurgeDeadletterQueueMessages_Click(object, EventArgs), HandleQueueControl.btnPurgeMessages_Click(object, EventArgs), HandleQueueControl.cancelScheduledMessageToolStripMenuItem_Click(object, EventArgs), WaitCursorScope.WaitCursorScope(Form), MessageForm.MessageForm(QueueInfo, MessageForm.QueueType, IEnumerable<BrokeredMessage>, ServiceBusHelper, WriteToLogDelegate), MessageForm.MessageForm(QueueInfo, MessageForm.QueueType, BrokeredMessage, ServiceBusHelper, WriteToLogDelegate), ServiceBusExplorer.UIHelpers.DataGridViewHelper, HandleQueueControl.deadletterDataGridView (+34 more)

### Community 120 - "Event Grid Resource Discovery"
Cohesion: 0.20
Nodes (41): ListenerResubmissionTests.Sender.Calls, ListenerResubmissionTests.CancelledStateSelectionNeverCreatesAClient(), ListenerResubmissionTests.CleanupFailuresAreLoggedWithoutChangingTheSendOutcome(bool), ListenerResubmissionTests.Helper.client, ServiceBusExplorer.Tests.Helpers.ListenerResubmissionTests.Client, ListenerResubmissionTests.Helper.Clients, ListenerResubmissionTests.Client.CreateFailure, ListenerResubmissionTests.Client.CreateSender(string, ServiceBusSenderOptions) (+33 more)

### Community 121 - "Destructive Read Result Retention"
Cohesion: 0.10
Nodes (2): ConnectForm, ServiceBusExplorer.Forms

### Community 122 - "Registration Query Dialog"
Cohesion: 0.10
Nodes (41): HandleSubscriptionControl.ActionExpression, TextForm.btnCancel, TextForm.btnCancel_Click(object, EventArgs), TextForm.btnClear, TextForm.btnClear_Click(object, EventArgs), TextForm.btnOk_Click(object, EventArgs), TextForm.btnOk, TextForm.btnOpen (+33 more)

### Community 123 - "Search Icons and Logos"
Cohesion: 0.09
Nodes (41): Program.Application_ThreadException(object, ThreadExceptionEventArgs), MainForm.ApplyTreeViewFilter(string), ServiceBusExplorer.CommandLineOptions, MainForm.ConnectAndPublishSettings(Func<bool>, ConnectivityMode, bool, string, string, string), ServiceBusExplorer.Tests.Forms.ConnectionSettingsPublicationTests, CommandLineOptions.ConnectionString, ServiceBusHelper.ConnectivityMode, MainForm.ConnectWithSettings(Func<bool>, ConnectivityMode, bool, List<string>, string, string, string) (+33 more)

### Community 124 - "Transaction Settlement Progress"
Cohesion: 0.09
Nodes (41): HandlePartitionControl.BeginSequenceNumber, HandlePartitionControl.btnRefresh_Click(object, EventArgs), HandlePartitionControl.btnRefresh, HandlePartitionControl.button_MouseEnter(object, EventArgs), HandlePartitionControl.button_MouseLeave(object, EventArgs), HandlePartitionControl.components, HandlePartitionControl.copyPartitionInformationToClipboardMenuItem_Click(object, EventArgs), HandlePartitionControl.copyPartitionInformationToClipboardMenuItem (+33 more)

### Community 125 - "Enumerated Value Selection"
Cohesion: 0.12
Nodes (41): DesktopMessage.BodyText, ListenerControl.brokeredMessage, DesktopMessage.ContentType, DesktopMessage.CopyForSend(), DesktopMessage.CorrelationId, DesktopMessage.DesktopMessage(ServiceBusReceivedMessage), DesktopMessage.DesktopMessage(ServiceBusMessage), ServiceBusExplorer.Helpers.DesktopMessage (+33 more)

### Community 126 - "Main Window Layout and Logs"
Cohesion: 0.11
Nodes (41): GripBounds.Bottom, GripBounds.BottomLeft, GripBounds.BottomRight, NativeMethods.CBN_DROPDOWN, GripBounds.clientRectangle, GripBounds.ClientRectangle, GripBounds.CornerGripSize, Popup.CreateParams (+33 more)

### Community 127 - "Repository and Version Maintenance"
Cohesion: 0.14
Nodes (39): MessageFormResubmissionTests.DlqCloneInspector.AfterReceiveMessage(BrokeredMessage), MessageFormResubmissionTests.DlqCloneInspector.BeforeSendMessage(BrokeredMessage), ServiceBusExplorer.Helpers.ServiceBusReceivedMessageAdapter.BrokerIdentity, HandleQueueControl.CanCancelScheduledMessages(IEnumerable<BrokeredMessage?>), ServiceBusReceivedMessageAdapter.CaptureIdentity(BrokeredMessage), ServiceBusReceivedMessageAdapter.CloneForResubmission(BrokeredMessage), ServiceBusReceivedMessageAdapter.CopyReceivedProperties(ServiceBusReceivedMessage, BrokeredMessage, string, string), ServiceBusReceivedMessageAdapter.CreateBodyRow(ServiceBusReceivedMessage) (+31 more)

### Community 128 - "On-Off Brokered Message Generation"
Cohesion: 0.12
Nodes (40): DarkToolStripRenderer.DarkColorTable.ButtonCheckedGradientBegin, DarkToolStripRenderer.DarkColorTable.ButtonCheckedGradientEnd, DarkToolStripRenderer.DarkColorTable.ButtonCheckedGradientMiddle, DarkToolStripRenderer.DarkColorTable.ButtonPressedGradientBegin, DarkToolStripRenderer.DarkColorTable.ButtonPressedGradientEnd, DarkToolStripRenderer.DarkColorTable.ButtonPressedGradientMiddle, DarkToolStripRenderer.DarkColorTable.ButtonSelectedGradientBegin, DarkToolStripRenderer.DarkColorTable.ButtonSelectedGradientEnd (+32 more)

### Community 129 - "Partition Event Inspection"
Cohesion: 0.15
Nodes (2): ServiceBusExplorer.Helpers, TwoFilesConfiguration

### Community 130 - "Brokered Message Binary Serialization"
Cohesion: 0.05
Nodes (38): ClientSettingsProvider.ServiceUri application setting, connectivityMode application setting, debug application setting, encoding application setting, file application setting, label application setting, message application setting, messageDeferProvider application setting (+30 more)

### Community 131 - "Topic Load Test Parameters"
Cohesion: 0.06
Nodes (1): PartitionListenerControl

### Community 132 - "Dropdown Checkbox Appearance"
Cohesion: 0.05
Nodes (1): TestTopicControl

### Community 133 - "Registration Paging and Filtering"
Cohesion: 0.06
Nodes (13): AccidentalDeletionPreventionCheckControl, ServiceBusExplorer.Controls, CheckBoxComboBoxListControlContainer, GroupBoxConstants, Grouper, ServiceBusExplorer.Controls, HandleEventGridNamespaceControl, ServiceBusExplorer.Controls (+5 more)

### Community 134 - "Session Selection and Refresh"
Cohesion: 0.14
Nodes (38): AboutForm.AboutForm_KeyPress(object, KeyPressEventArgs), ShapeCollection.Add(Shape), Shape.BackColor, Picture.bitmap, Picture.Picture(Bitmap), AboutForm.AboutForm(), Shape.Draw(Graphics), Shape.ForeColor (+30 more)

### Community 135 - "Message Retrieval Mode Selection"
Cohesion: 0.12
Nodes (38): RuleInfo.Action, ServiceBusRule.AddRule(SubscriptionInfo, RuleInfo), ServiceBusHelper.AddRule(SubscriptionInfo, RuleInfo), IServiceBusRule.AddRule(SubscriptionInfo, RuleInfo), ServiceBusManagementClient.CreateRule(string, string, RuleInfo), RuleInfo.RuleInfo(), RuleInfo.RuleInfo(RuleDescription), RuleInfo.RuleInfo(RuleProperties) (+30 more)

### Community 136 - "Queue Purge and Dead-Letter Repair"
Cohesion: 0.26
Nodes (38): EventGridArmTransport.AddKeys(string), EventGridArmTransport.AddRefresh(params string[]), EventGridArmTransport.AddResponse(object, HttpStatusCode, Func<Task>), EventGridArmTransport.AddTopicPage(string[], string), EventGridLibraryTests.TestLibrary.CreateReceiverClient(Uri, string, string, AzureKeyCredential), EventGridLibraryTests.CreateSubscriptionAsync_CreatesQueueSubscriptionUnderTheNamespaceTopic(), EventGridLibraryTests.TestLibrary.TestLibrary(EventGridArmTransport, int, WriteToLogDelegate), EventGridLibraryTests.DeniedTopicKeyLeavesOtherTopicsAvailableAndCanBeRetried() (+30 more)

### Community 137 - "Queue Filter Expression Builder"
Cohesion: 0.15
Nodes (37): DestructiveReadRetentionTests.Inspector.AfterReceiveMessage(BrokeredMessage), DestructiveReadRetentionTests.Reader.batches, DestructiveReadRetentionTests.Inspector.BeforeSendMessage(BrokeredMessage), DestructiveReadRetentionTests.Reader.Calls, ServiceBusExplorer.Tests.Helpers.DestructiveReadRetentionTests.Client, DestructiveReadRetentionTests.Client.CreateReceiver(string, string, ServiceBusReceiverOptions), DestructiveReadRetentionTests.Client.CreateReceiver(string, ServiceBusReceiverOptions), DestructiveReadRetentionTests.Client.Client(DestructiveReadRetentionTests.Reader) (+29 more)

### Community 138 - "Queue Load Test Parameters"
Cohesion: 0.12
Nodes (38): GetRegistrationsMethod.All, RegistrationsForm.btnCancel_Click(object, EventArgs), RegistrationsForm.btnCancel, RegistrationsForm.btnOk_Click(object, EventArgs), RegistrationsForm.btnOk, RegistrationsForm.btnPnsHandle, HandleNotificationHubControl.btnRefreshRegistrations_Click(object, EventArgs), HandleNotificationHubControl.btnRegistrations_Click(object, EventArgs) (+30 more)

### Community 139 - "Namespace Backup and Restore"
Cohesion: 0.12
Nodes (37): Resources.AzureLogo, AboutForm.azureLogoBitmap, ThemeManager.brandLogos, Resources.Clouds, Resources.Culture, Resources.FindByDateExtension, Resources.FindByDateExtensionRaised, Resources.FindExtension (+29 more)

### Community 140 - "Asynchronous Session Message Handling"
Cohesion: 0.08
Nodes (38): HandleSubscriptionControl.bindingSessions, HandleSubscriptionControl.btnRefresh_Click(object, EventArgs), HandleSubscriptionControl.btnSessions_Click(object, EventArgs), HandleSubscriptionControl.deadletterMainSplitContainer, HandleSubscriptionControl.deadletterSplitContainer, HandleSubscriptionControl.DeadletterTabPage, HandleSubscriptionControl.DisablePage(string), HandleSubscriptionControl.DrawTabControlTabs(TabControl, DrawItemEventArgs, ImageList) (+30 more)

### Community 141 - "Property Grid Color Editing"
Cohesion: 0.14
Nodes (37): StandardValueEditorUI.AddBits(Type, ref object, object), StandardValueEditorUI.columnHeader1, StandardValueEditorUI.components, StandardValueEditorUI.TagItem.TagItem(StandardValueAttribute), StandardValueEditorUI.StandardValueEditorUI(), StandardValueEditorUI.Dispose(bool), StandardValueEditorUI.DoBitsExist(Type, object, object), StandardValueEditor.EditValue(ITypeDescriptorContext, IServiceProvider, object) (+29 more)

### Community 142 - "Property Resource Localization"
Cohesion: 0.07
Nodes (37): MainForm.AsyncWriteToLog(), MainForm.cancellationTokenSource, MainForm.clearAllToolStripMenuItem_Click(object, EventArgs), MainForm.clearLog_Click(object, EventArgs), MainForm.clearSelectedToolStripMenuItem_Click(object, EventArgs), MainForm.copyAllToolStripMenuItem_Click(object, EventArgs), MainForm.copySelectedToolStripMenuItem_Click(object, EventArgs), MainForm.MainForm() (+29 more)

### Community 143 - "Consumer Group and Relay Management"
Cohesion: 0.07
Nodes (2): HandleEventHubControl, ServiceBusExplorer.Controls

### Community 144 - "ReSharper Solution Preferences"
Cohesion: 0.07
Nodes (2): HandleTopicControl, ServiceBusExplorer.Controls

### Community 145 - "Windows Pilot Visual Comparisons"
Cohesion: 0.13
Nodes (34): OnOffDeviceBrokeredMessageGenerator.AlertPercentage, OnOffDeviceBrokeredMessageGenerator.AlertPercentageDescription, OnOffDeviceBrokeredMessageGenerator.AlertState, OnOffDeviceBrokeredMessageGenerator.AlertStateDescription, OnOffDeviceBrokeredMessageGenerator.BrokeredMessageCreatedFormat, OnOffDeviceBrokeredMessageGenerator.City, OnOffDeviceBrokeredMessageGenerator.CityDescription, OnOffDeviceBrokeredMessageGenerator.Country (+26 more)

### Community 146 - "Event Grid Connection Dialog"
Cohesion: 0.09
Nodes (35): PartitionListenerControl.AsyncTrackEventData(), PartitionListenerControl.btnClear_Click(object, EventArgs), PartitionListenerControl.cleared, PartitionListenerControl.clearing, PartitionListenerControl.components, PartitionListenerControl.containerForm, PartitionListenerControl.CreateFileName(), EventDataMessage.EventDataMessage(EventDataEnvelope, string, long, string, long, DateTime) (+27 more)

### Community 147 - "Central Dependency Compatibility"
Cohesion: 0.06
Nodes (35): TestTopicControl.checkBoxReceiverThinkTime, TestTopicControl.checkBoxReceiverThinkTime_CheckedChanged(object, EventArgs), TestTopicControl.DefaultFilterExpression, TestTopicControl.FilesTabPage, TestTopicControl.filter, TestTopicControl.FilterExpressionIsNotValid, TestTopicControl.GeneratorTabPage, TestTopicControl.messageCount (+27 more)

### Community 148 - "Event Grid Client Test Doubles"
Cohesion: 0.14
Nodes (2): DebugVersionInformation_IsVisibleButCannotOpenAnUpgradePrompt(), ThemeReviewTests

### Community 149 - "Listener Information Refresh"
Cohesion: 0.08
Nodes (2): HandleRelayControl, ServiceBusExplorer.Controls

### Community 150 - "Replayable Message Body Streams"
Cohesion: 0.14
Nodes (34): CheckBoxProperties.Appearance, CheckBoxProperties._Appearance, CheckBoxComboBoxItem.ApplyProperties(CheckBoxProperties), CheckBoxProperties._AutoCheck, CheckBoxProperties.AutoCheck, CheckBoxProperties._AutoEllipsis, CheckBoxProperties.AutoEllipsis, CheckBoxProperties._AutoSize (+26 more)

### Community 151 - "Topic Test Message Files"
Cohesion: 0.13
Nodes (34): HandleNotificationHubControl.ApplyRegistrationPage(bool, ICollectionQueryResult<RegistrationDescription>), HandleNotificationHubControl.btnFirstRegistrationPage_Click(object, EventArgs), HandleNotificationHubControl.btnLastRegistrationPage_Click(object, EventArgs), HandleNotificationHubControl.btnNextRegistrationPage_Click(object, EventArgs), HandleNotificationHubControl.btnPreviousRegistrationPage_Click(object, EventArgs), RegistrationPageRequests<TQuery>.CanPage, RegistrationPageRequests<TQuery>.CommittedQuery, RegistrationPageRequests<TQuery>.Request.Request(TQuery, bool) (+26 more)

### Community 152 - "Queue Test Message Files"
Cohesion: 0.18
Nodes (33): ServiceBusExplorer.Tests.Controls.SessionBrowserControlTests.BrowserHelper, SessionBrowserControlTests.ClosingControlCancelsDiscoveryAndIgnoresLateCompletion(bool, bool), SessionBrowserControlTests.CompleteReadAndCheckDisplay(TextBox, TaskCompletionSource<byte[]>, string), SessionInfo.SessionInfo(string), SessionBrowserControlTests.BrowserHelper.BrowserHelper(), SessionBrowserControlTests.FailedRefreshPreservesSingleSelectedRowAndDetails(bool), SessionBrowserControlTests.Find<T>(Control, string), SessionBrowserControlTests.BrowserHelper.GetMessageSessionsFromModernDataPlane(string, string, CancellationToken) (+25 more)

### Community 153 - "Desktop Connectivity Defaults"
Cohesion: 0.13
Nodes (34): ReceiveModeForm.btnAll, ReceiveModeForm.btnCancel, ReceiveModeForm.btnCancel_Click(object, EventArgs), ReceiveModeForm.btnOk, ReceiveModeForm.btnOk_Click(object?, EventArgs?), ReceiveModeForm.btnPeek, ReceiveModeForm.btnReceive, ReceiveModeForm.btnTop (+26 more)

### Community 154 - "Administration Import Contract Tests"
Cohesion: 0.11
Nodes (2): ServiceBusExplorer.Helpers, ServiceBusManagementClient

### Community 155 - "Threshold Telemetry Event Generation"
Cohesion: 0.11
Nodes (1): ServiceBusManagementClientTests

### Community 156 - "Event Grid Subscription Filters"
Cohesion: 0.09
Nodes (1): TestRelayControl

### Community 157 - "Namespace Entity URI Construction"
Cohesion: 0.10
Nodes (1): TestSubscriptionControl

### Community 158 - "Message Editor Folding Colors"
Cohesion: 0.11
Nodes (33): FilterForm.AndOperator, FilterForm.btnCancel, FilterForm.btnClear, FilterForm.btnOk, FilterForm.button_MouseEnter(object, EventArgs), FilterForm.button_MouseLeave(object, EventArgs), FilterForm.CalculateLastColumnWidth(), FilterForm.cboMessageCountOperator (+25 more)

### Community 159 - "Application Version Display"
Cohesion: 0.06
Nodes (33): TestQueueControl.DefaultFilterExpression, TestQueueControl.FilesTabPage, TestQueueControl.filter, TestQueueControl.FilterExpressionIsNotValid, TestQueueControl.GeneratorTabPage, TestQueueControl.messageCount, TestQueueControl.MessageCountMustBeANumber, TestQueueControl.NoMessageSelected (+25 more)

### Community 160 - "Event Grid Webhook Provisioning"
Cohesion: 0.11
Nodes (3): ServiceBusExplorer.Tests.Forms, ThemeManagerTests, ThemeUiCollection

### Community 161 - "Batched Partition Checkpoints"
Cohesion: 0.09
Nodes (2): HandleConsumerGroupControl, ServiceBusExplorer.Controls

### Community 162 - "Queue Test Worker Shutdown"
Cohesion: 0.23
Nodes (32): ImportExportHelper.ActionEntity, ImportExportHelper.ApnsCredentialEntity, ImportExportHelper.AuthorizationRuleList, ImportExportHelper.CorrelationFilterEntity, ImportExportHelper.CreateAction(XElement), ImportExportHelper.CreateApnsCredential(XElement), ImportExportHelper.CreateConsumerGroups(ServiceBusHelper, IEnumerable<XElement>), ImportExportHelper.CreateEventHubs(ServiceBusHelper, IEnumerable<XElement>) (+24 more)

### Community 163 - "Threshold Brokered Message Generation"
Cohesion: 0.13
Nodes (32): IBrokeredMessageInspector.AfterReceiveMessage(BrokeredMessage), CustomMessageSessionAsyncHandlerConfiguration.AutoComplete, CustomMessageSessionAsyncHandler.configuration, CustomMessageSessionAsyncHandlerFactory.Configuration, CustomMessageSessionAsyncHandlerFactory.CreateInstance(MessageSession, BrokeredMessage), CustomMessageSessionAsyncHandlerFactory.CustomMessageSessionAsyncHandlerFactory(CustomMessageSessionAsyncHandlerConfiguration), CustomMessageSessionAsyncHandler.CustomMessageSessionAsyncHandler(CustomMessageSessionAsyncHandlerConfiguration), ServiceBusExplorer.Helpers.CustomMessageSessionAsyncHandler (+24 more)

### Community 164 - "Localized Enumeration Values"
Cohesion: 0.09
Nodes (32): ColorEditingControl.ApplyCellStyleToEditingControl(DataGridViewCellStyle), ThemeManager.BlendTowards(Color, Color, double), DataGridViewColorPickerColumn.CellTemplate, ColorCell.ChooseTextColorForSwatch(Color), ServiceBusExplorer.Controls.ColorCell, ServiceBusExplorer.UIHelpers.ColorContrast, ServiceBusExplorer.Controls.ColorEditingControl, ColorEditingControl.ColorEditingControl_Click(object, EventArgs) (+24 more)

### Community 165 - "Listener Message Saving and Resubmission"
Cohesion: 0.13
Nodes (30): IResourceAttribute.AssemblyFullName, ClassResourceAttribute.AssemblyFullName, PropertyResourceAttribute.AssemblyFullName, ClassResourceAttribute.assemblyFullName, ClassResourceAttribute.baseName, IResourceAttribute.BaseName, ClassResourceAttribute.BaseName, PropertyResourceAttribute.BaseName (+22 more)

### Community 166 - "Shared Utilities Assembly"
Cohesion: 0.15
Nodes (31): ServiceBusConsumerGroup.ConsumerGroupCreated, ServiceBusConsumerGroup.ConsumerGroupDeleted, ServiceBusConsumerGroup.ConsumerGroupDescriptionCannotBeNull, ServiceBusConsumerGroup.ConsumerGroupUpdated, ServiceBusConsumerGroup.CreateConsumerGroup(ConsumerGroupDescription), ServiceBusEventHub.CreateEventHub(EventHubDescription), ServiceBusRelay.CreateRelay(RelayDescription), ServiceBusRelay.ServiceBusRelay(ServiceBusNamespace, NamespaceManager) (+23 more)

### Community 167 - "Subscription Test Throughput Tracking"
Cohesion: 0.07
Nodes (11): DeadLetterMessageHandler, MixedReceiver, Handler, FailingReceiver, FakeClient, FakeSender, Handler, Reader (+3 more)

### Community 168 - "Operation Retry Policies"
Cohesion: 0.19
Nodes (2): ConnectFormEntraTests, ServiceBusExplorer.Tests.Forms

### Community 169 - "Topic and Subscription Lifecycle"
Cohesion: 0.06
Nodes (30): ReSharper CodeEditing / Intellisense / CodeCompletion, ReSharper CodeEditing / Intellisense / LookupWindow, ReSharper CodeEditing / Localization / CSharpLocalizationOptions, ReSharper CodeInspection / ExcludedFiles / FileMasksToSkip, ReSharper CodeInspection / ExcludedFiles / FilesAndFoldersToSkip2, ReSharper CodeInspection / Highlighting / AnalysisEnabled, ReSharper CodeInspection / Highlighting / CodeIssueFilter, ReSharper CodeInspection / Highlighting / InspectionSeverities (+22 more)

### Community 170 - "Brokered Message Inspection Logs"
Cohesion: 0.08
Nodes (14): Attribute, ClassResourceAttribute, ServiceBusExplorer.Helpers, EnumResourceAttribute, ServiceBusExplorer.Helpers, IdAttribute, ServiceBusExplorer.Helpers, PropertyResourceAttribute (+6 more)

### Community 171 - "Entity Action Parameter Dialog"
Cohesion: 0.07
Nodes (13): Button, ColorCell, ColorEditingControl, DataGridViewColorPickerColumn, ServiceBusExplorer.Controls, CalendarCell, CalendarEditingControl, DataGridViewDateTimePickerColumn (+5 more)

### Community 172 - "Listener and Relay Windows"
Cohesion: 0.08
Nodes (9): CollectionBase, AboutForm, Pentagon, Picture, ServiceBusExplorer.Forms, Shape, ShapeCollection, Square (+1 more)

### Community 173 - "Event Hub Inspection Logs"
Cohesion: 0.22
Nodes (31): FastColoredTextBox, Visual Studio WinForms designer, docs/migration/, docs/migration/net11-phase-2/, Phase 2 Windows desktop pilot, Fresh pilot replay message, Isolated Framework and pilot outputs, WinForms designer round-trip (+23 more)

### Community 174 - "Property Display Metadata"
Cohesion: 0.14
Nodes (31): EventGridConnectForm.btnCancel, EventGridConnectForm.btnCancel_Click(object, EventArgs), EventGridConnectForm.btnCustomCloud, EventGridConnectForm.btnOk, EventGridConnectForm.btnOk_Click(object, EventArgs), EventGridConnectForm.btnPublicCloud, EventGridConnectForm.cloudGroupBox, EventGridConnectForm.CloudTenant (+23 more)

### Community 175 - "Shared Access Policy Rights"
Cohesion: 0.15
Nodes (2): ServiceBusExplorer.Tests.Helpers, TwoFilesConfigurationTests

### Community 176 - "Collection Property Editor"
Cohesion: 0.10
Nodes (6): ClearQueues(), DashboardControl, DashboardRow, LoadDataAsync(), ServiceBusExplorer.Controls, ShowQueues()

### Community 177 - "Notification Hub Lifecycle Events"
Cohesion: 0.11
Nodes (27): EventGridLibraryTests.FakeEventGridReceiverClient.AcknowledgeAsync(IEnumerable<string>, CancellationToken), EventGridLibraryTests.FakeEventGridReceiverClient.AcknowledgeCalls, EventGridLibraryTests.FakeEventGridReceiverClient.AcknowledgeError, EventGridLibraryTests.FakeEventGridSenderClient.BatchEvents, EventGridLibraryTests.FakeResponse.ClientRequestId, EventGridLibraryTests.FakeResponse.ContainsHeader(string), EventGridLibraryTests.FakeResponse.ContentStream, EventGridLibraryTests.TestLibrary.CreateSenderClient(Uri, string, AzureKeyCredential) (+19 more)

### Community 178 - "On-Off Telemetry Event Generation"
Cohesion: 0.09
Nodes (30): ListenerControl.ActiveMessageCount, ListenerControl.btnClose_Click(object, EventArgs), ListenerControl.components, ListenerControl.copyEntityInformationToClipboardMenuItem_Click(object, EventArgs), ListenerControl.DeadletterCount, ListenerControl.disposalReady, ListenerControl.disposalStarted, ListenerControl.Dispose(bool) (+22 more)

### Community 179 - "Sortable Property Binding Lists"
Cohesion: 0.12
Nodes (29): ZipBrokeredMessageInspector.AfterReceiveMessage(BrokeredMessage), ServiceBusDataPlaneCompatibilityTests.StreamSenderInspector.AfterReceiveMessage(BrokeredMessage), ServiceBusDataPlaneCompatibilityTests.StreamSenderInspector.BeforeSendMessage(BrokeredMessage), ZipBrokeredMessageInspector.BeforeSendMessage(BrokeredMessage), BrokeredMessageExtensions.BodyStreamPropertyInfo, ServiceBusExplorer.Helpers.BrokeredMessageExtensions, ServiceBusDataPlaneCompatibilityTests.StreamSenderInspector.bytes, MessageReplayBody.CachedValue (+21 more)

### Community 180 - "Event Grid Publishing Dialog"
Cohesion: 0.11
Nodes (23): WindowsPhoneNotificationXmlBuilder.AppendTileElement(StringBuilder, bool, string, string, bool, bool, bool), WindowsPhoneNotificationXmlBuilder.Create(string, params string[]), WindowsPhoneNotificationXmlBuilder.CreateRaw(string), WindowsPhoneNotificationXmlBuilder.CreateTile(string, string, string, string, string, string, string, string, string, string, bool, bool, bool, bool, bool, bool, bool, bool, bool, bool, bool, bool, bool, bool, bool, bool, bool, bool, bool, bool), WindowsPhoneNotificationXmlBuilder.CreateToast(string, string, string), ServiceBusExplorer.NotificationHubs.Helpers.WindowsPhoneNotificationXmlBuilder, src/NotificationHubs/, src/NotificationHubs/Helpers/ (+15 more)

### Community 181 - "Namespace Tree Filtering"
Cohesion: 0.09
Nodes (30): TestTopicControl.btnClearFiles, TestTopicControl.btnClearFiles_Click(object, EventArgs), TestTopicControl.btnOpenFile_Click(object, EventArgs), TestTopicControl.btnSelectFiles_Click(object, EventArgs), TestTopicControl.cboMessageFormat, TestTopicControl.cboMessageFormat_SelectedIndexChanged(object, EventArgs), TestTopicControl.checkBoxFileName, TestTopicControl.checkBoxFileName_CheckedChanged(object, EventArgs) (+22 more)

### Community 182 - "Property Grid Category Ordering"
Cohesion: 0.10
Nodes (30): TestQueueControl.btnClearFiles, TestQueueControl.btnClearFiles_Click(object, EventArgs), TestQueueControl.btnOpenFile_Click(object, EventArgs), TestQueueControl.btnSelectFiles_Click(object, EventArgs), TestQueueControl.cboMessageFormat, TestQueueControl.cboMessageFormat_SelectedIndexChanged(object, EventArgs), TestQueueControl.checkBoxFileName, TestQueueControl.checkBoxFileName_CheckedChanged(object, EventArgs) (+22 more)

### Community 183 - "Notification Certificate Upload"
Cohesion: 0.07
Nodes (28): certificateThumbprint application setting, ClientSettingsProvider.ServiceUri application setting, connectivityMode application setting, debug application setting, encoding application setting, file application setting, label application setting, message application setting (+20 more)

### Community 184 - "Queue and Topic Test Windows"
Cohesion: 0.13
Nodes (27): ServiceBusTransactionProgressTests.FailingReceiver.AbandonMessageAsync(ServiceBusReceivedMessage, IDictionary<string, object>, CancellationToken), ServiceBusTransactionProgressTests.FailingInspector.AfterReceiveMessage(BrokeredMessage), ServiceBusTransactionProgressTests.FailingBatchInspector.AfterReceiveMessage(BrokeredMessage), ServiceBusTransactionProgressTests.FailingInspector.BeforeSendMessage(BrokeredMessage), ServiceBusTransactionProgressTests.FailingBatchInspector.BeforeSendMessage(BrokeredMessage), ServiceBusTransactionProgressTests.FailingBatchInspector.Calls, ServiceBusTransactionProgressTests.FailingBatchInspector.check, ServiceBusTransactionProgressTests.FailingReceiver.Completed (+19 more)

### Community 185 - "Subscription Receiver Test Options"
Cohesion: 0.21
Nodes (29): ServiceBusManagementClientTests.AdjacentCorrelationPropertiesAllSurviveCompactXml(), ServiceBusManagementClientTests.AmbiguousBackupWithUnavailableTierStopsBeforeAnyCreation(), ServiceBusManagementClientTests.BackupNamespace, ServiceBusManagementClientTests.BrokerStringCorrelationExportRoundTripsUnicodeWhitespaceAndAdjacentProperties(), ServiceBusManagementClientTests.FakeAdministrationClient.CreatedQueue, ServiceBusManagementClientTests.FakeAdministrationClient.CreatedRule, ImportExportHelper.ImportExportHelper(WriteToLogDelegate), ServiceBusManagementClientTests.DirectCorrelationPropertyTextRejectsBeforeAnyMutation(string) (+21 more)

### Community 186 - "Entity File Import and Export"
Cohesion: 0.15
Nodes (28): ThresholdDeviceEventDataGenerator.City, ThresholdDeviceEventDataGenerator.CityDescription, ThresholdDeviceEventDataGenerator.Country, ThresholdDeviceEventDataGenerator.CountryDescription, ThresholdDeviceEventDataGenerator.ThresholdDeviceEventDataGenerator(), ThresholdDeviceEventDataGenerator.CustomProperties, ThresholdDeviceEvent.DeviceId, ThresholdDeviceEventDataGenerator.EventDataCreatedFormat (+20 more)

### Community 187 - "Themed Native Input Borders"
Cohesion: 0.10
Nodes (7): EventGridDataPlaneException, EventGridExplorerLibrary, EventGridLibrary, NamespaceClients, TopicClients, TopicState, InvalidOperationException

### Community 188 - "Gradient Panel Headers"
Cohesion: 0.21
Nodes (2): ImportExportHelper, ServiceBusExplorer.Helpers

### Community 189 - "JSON Message Formatting"
Cohesion: 0.18
Nodes (13): net472, netstandard2.0, Azure.Identity, Azure.ResourceManager.EventHubs, Microsoft.Azure.Services.AppAuthentication, Microsoft.CSharp, Newtonsoft.Json, System.Resources.Extensions (+5 more)

### Community 190 - "Container Window Log Handling"
Cohesion: 0.30
Nodes (28): EventGridFilterFactory.AddFilterForBoolEquals(), EventGridFilterFactory.AddFilterForIsNotNull(), EventGridFilterFactory.AddFilterForIsNullOrUndefined(), EventGridFilterFactory.AddFilterForNumberGreaterThan(), EventGridFilterFactory.AddFilterForNumberGreaterThanOrEquals(), EventGridFilterFactory.AddFilterForNumberIn(), EventGridFilterFactory.AddFilterForNumberInRange(), EventGridFilterFactory.AddFilterForNumberLessThan() (+20 more)

### Community 191 - "Subscription Test Worker Shutdown"
Cohesion: 0.14
Nodes (28): ServiceBusEntity.ChinaServiceBusPostfix, ServiceBusEntity.CloudServiceBusPostfix, ServiceBusEntity.ServiceBusEntity(ServiceBusNamespace, Uri), ServiceBusEntity.ServiceBusEntity(ServiceBusNamespace, NamespaceManager), ServiceBusEntity.DefaultScheme, ServiceBusExplorer.WindowsAzure.IServiceBusEntity.EventHandler, ServiceBusEntity.GermanyServiceBusPostfix, ServiceBusConsumerGroup.GetConsumerGroupUri(string, string) (+20 more)

### Community 192 - "Shared Messaging Test Controls"
Cohesion: 0.07
Nodes (10): ChangeQueueStatusForm, ServiceBusExplorer.Forms, ChangeStatusForm, ServiceBusExplorer.Forms, CreateEventGridTopicForm, ServiceBusExplorer.Forms, EventGridConnectForm, ServiceBusExplorer.Forms (+2 more)

### Community 193 - "Event Grid Topic Properties"
Cohesion: 0.11
Nodes (2): MainForm, ServiceBusExplorer.Forms

### Community 194 - "Monitoring Rules and States"
Cohesion: 0.12
Nodes (21): System.Drawing.Color, ListenerControl.pictFindMessages.Image, ListenerControl.txtMessageText.CollapseMarkerBackColor, ListenerControl.txtMessageText.CollapseMarkerBorderColor, ListenerControl.txtMessageText.CollapseMarkerForeColor, ListenerControl.txtMessageText.ExpandMarkerBackColor, ListenerControl.txtMessageText.ExpandMarkerBorderColor, ListenerControl.txtMessageText.ExpandMarkerForeColor (+13 more)

### Community 195 - "Explorer Startup and Resources"
Cohesion: 0.13
Nodes (27): ServiceBusExplorer.Forms.AboutForm, AboutForm.AboutForm_Load(object, EventArgs), ContainerForm.aboutToolStripMenuItem_Click(object, EventArgs), MainForm.aboutToolStripMenuItem_Click(object, EventArgs), AboutForm.blogLinkLabel, AboutForm.blogLinkLabel_LinkClicked(object, LinkLabelLinkClickedEventArgs), AboutForm.components, AboutForm.Dispose(bool) (+19 more)

### Community 196 - "Design-Time Property Services"
Cohesion: 0.14
Nodes (27): EventGridControlPlaneClient.armclient, EventGridControlPlaneClient.AuthorityHostUri, EventGridControlPlaneClient.CreateArmClient(), EventGridControlPlaneClient.CreateArmId(string, string), EventGridArmTransport.CreateClient(), EventGridControlPlaneClient.CreateNamespaceTopicAsync(string, string, string), IEventGridControlPlaneClient.CreateNamespaceTopicAsync(string, string, string), EventGridControlPlaneClient.CreateNamespaceTopicEventSubscriptionAsync(string, string, string, string, string, List<Dictionary<string, string>>, List<string>) (+19 more)

### Community 197 - "Session Browsing Without Locks"
Cohesion: 0.25
Nodes (27): EventHubCheckpointBatch.batchSize, PartitionListenerControl.blockingCollection, EventHubCheckpointBatch.checkpoint, PartitionListenerControl.checkpointBatches, EventHubCheckpointBatch.count, EventHubCheckpointBatch.EventHubCheckpointBatch(int, TimeSpan, Func<PartitionCheckpoint, Task>, Func<DateTimeOffset>), EventHubCheckpointBatch.EventHubCheckpointBatch(int, TimeSpan, Func<Lease, Task>, Func<DateTimeOffset>), PartitionListenerControl.dateTime (+19 more)

### Community 198 - "Event Grid Namespace Properties"
Cohesion: 0.09
Nodes (27): TestQueueControl.blockingCollection, TestQueueControl.brokeredMessageGenerator, TestQueueControl.btnCancel_Click(object, EventArgs), TestQueueControl.CancelActions(), TestQueueControl.CancelActionsCoreAsync(), TestQueueControl.cancelActionsTask, TestQueueControl.closeRequested, TestQueueControl.disposalReady (+19 more)

### Community 199 - "Transfer Dead-Letter Property Inspection"
Cohesion: 0.17
Nodes (26): ThresholdDeviceBrokeredMessageGenerator.BrokeredMessageCreatedFormat, ThresholdDeviceBrokeredMessageGenerator.City, ThresholdDeviceBrokeredMessageGenerator.CityDescription, ThresholdDeviceBrokeredMessageGenerator.Country, ThresholdDeviceBrokeredMessageGenerator.CountryDescription, ThresholdDeviceBrokeredMessageGenerator.ThresholdDeviceBrokeredMessageGenerator(), ThresholdDeviceBrokeredMessageGenerator.CustomProperties, ThresholdDeviceBrokeredMessageGenerator.EventId (+18 more)

### Community 200 - "Theme Regression Tests"
Cohesion: 0.18
Nodes (27): StandardValuesConverter.CanConvertFrom(ITypeDescriptorContext, Type), StandardValuesConverter.CanConvertTo(ITypeDescriptorContext, Type), StandardValuesConverter.ConvertFrom(ITypeDescriptorContext, CultureInfo, object), StandardValuesConverter.ConvertTo(ITypeDescriptorContext, CultureInfo, object, Type), StandardValueAttribute.StandardValueAttribute(string, string), StandardValueAttribute.StandardValueAttribute(object), StandardValueAttribute.Description, StandardValueAttribute.description (+19 more)

### Community 201 - "Event Hub Sender Cleanup"
Cohesion: 0.11
Nodes (27): ListenerControl.CreateFileName(), ListenerControl.currentMessageRowIndex, ListenerControl.DoubleClickMessage, ListenerControl.grouperMessageList, ListenerControl.grouperMessageList_CustomPaint(PaintEventArgs), ListenerControl.JsonExtension, ListenerControl.JsonFilter, ListenerControl.MessageFileFormat (+19 more)

### Community 202 - "Brokered Message Templates"
Cohesion: 0.13
Nodes (6): src/Utilities/, src/Utilities/Enums/, src/Utilities/Helpers/, AssemblyName = ServiceBusExplorer.Utilities, PackageId = ServiceBusExplorer.Utilities, RootNamespace = ServiceBusExplorer.Utilities

### Community 203 - "Entity Status Dialog"
Cohesion: 0.16
Nodes (1): FakeAdministrationClient

### Community 204 - "Dynamic Property Descriptors"
Cohesion: 0.20
Nodes (2): ServiceBusExplorer.Helpers, ServiceBusManagementMapper

### Community 205 - "Release Version Lookup Tests"
Cohesion: 0.10
Nodes (9): Receiver, BatchSession, DeadLetterReceiver, FailedSession, PartialSession, PeekReceiver, ServiceBusExplorer.Tests.Helpers, Session (+1 more)

### Community 206 - "Event Receive Count Dialog"
Cohesion: 0.15
Nodes (3): IsThemeExcludedControl(), ServiceBusExplorer.UIHelpers.Theming, ThemeManager

### Community 207 - "Queue Management Operations"
Cohesion: 0.07
Nodes (11): CustomCollectionEditor, ServiceBusExplorer.UIHelpers, CustomTextEditor, ServiceBusExplorer.UIHelpers, PropertyValuePaintEditor, ServiceBusExplorer.UIHelpers, ReadOnlyEditor, ServiceBusExplorer.UIHelpers (+3 more)

### Community 208 - "Management Export Regression Tests"
Cohesion: 0.10
Nodes (26): AnyCPU deployment, Azure.Identity, Azure.Identity.Broker, Central Package Management, CVE-2024-21319, Entity runtime counters, MainForm, Microsoft.Azure.NotificationHubs (+18 more)

### Community 209 - "Trackbar Border Styles"
Cohesion: 0.12
Nodes (26): ServiceBusHelper.AcceptNextSessionFromModernDataPlane(ServiceBusClient, string, string, ServiceBusReceiveMode, int, TimeSpan, CancellationToken), TestSubscriptionControl.actionCount, TestSubscriptionControl.BeginWorkerRegistration(), TestSubscriptionControl.btnStart_Click(object, EventArgs), TestSubscriptionControl.chart, TestSubscriptionControl.checkBoxReceiverEnableGraph, TestSubscriptionControl.checkBoxReceiverEnableStatistics, TestSubscriptionControl.checkBoxReceiverEnableStatistics_CheckedChanged(object, EventArgs) (+18 more)

### Community 210 - "Event Send Cancellation Tests"
Cohesion: 0.19
Nodes (26): RetryHelper.ActionCannotBeNull, RetryHelper.CaughtGenericException, RetryHelper.DefaultRetryCount, RetryHelper.DefaultRetryTimeout, RetryHelper.FuncCannotBeNull, RetryHelperTests.NoOpLog(string, bool), ServiceBusManagementClientTests.RequestFailures_AreNotRetriedByLegacyRetryHelper(), RetryHelper.RetryAction(Action, WriteToLogDelegate) (+18 more)

### Community 211 - "Registration Query Tests"
Cohesion: 0.15
Nodes (26): ServiceBusManagementClient.Address, ServiceBusTopic.CreateTopic(TopicInfo), TopicInfo.TopicInfo(string), ServiceBusTopic.ServiceBusTopic(ServiceBusNamespace, ServiceBusManagementClient), ServiceBusSubscription.DeleteSubscription(SubscriptionInfo), ServiceBusTopic.DeleteTopic(string), ServiceBusTopic.DeleteTopic(TopicInfo), ServiceBusManagementClient.DeleteTopicAsync(string) (+18 more)

### Community 212 - "New Release Notification Dialog"
Cohesion: 0.18
Nodes (25): LogBrokeredMessageInspector.AfterReceiveMessage(BrokeredMessage), LogBrokeredMessageInspector.BeforeSendMessage(BrokeredMessage), LogBrokeredMessageInspector.DateFormat, LogBrokeredMessageInspector.Dispose(), LogBrokeredMessageInspector.GetMessageText(BrokeredMessage), LogBrokeredMessageInspector.line, ServiceBusExplorer.Helpers.LogBrokeredMessageInspector, LogBrokeredMessageInspector.LogFileNameFormat (+17 more)

### Community 213 - "Subscription Management Operations"
Cohesion: 0.17
Nodes (26): ParameterForm.btnCancel, ParameterForm.btnCancel_Click(object, EventArgs), ParameterForm.btnOk, ParameterForm.btnOk_Click(object, EventArgs), ParameterForm.button_MouseEnter(object, EventArgs), ParameterForm.button_MouseLeave(object, EventArgs), ParameterForm.canBeNullList, ParameterForm.components (+18 more)

### Community 214 - "Namespace Relative Addresses"
Cohesion: 0.13
Nodes (26): ReceiveEventForm.btnCancel, ReceiveEventForm.btnCancel_Click(object, EventArgs), ReceiveEventForm.btnMax, ReceiveEventForm.btnOk, ReceiveEventForm.btnOk_Click(object, EventArgs), ReceiveEventForm.btnTop, ReceiveEventForm.components, ReceiveEventForm.ReceiveEventForm(WriteToLogDelegate) (+18 more)

### Community 215 - "GitHub Release Discovery"
Cohesion: 0.13
Nodes (26): ContainerForm.ConsumerGroupListenerFormat, ContainerForm.ContainerForm(ServiceBusHelper, MainForm, FormTypeEnum, SubscriptionWrapper), ContainerForm.ContainerForm(ServiceBusHelper, MainForm, ConsumerGroupDescription, IEnumerable<PartitionDescription>), ContainerForm.ContainerForm(MainForm, string, string, string, bool), ContainerForm.ContainerForm(ServiceBusHelper, MainForm, RelayDescription), ContainerForm.HeaderTextConsumerGroupListenerFormat, ContainerForm.HeaderTextIoTHubListenerFormat, ContainerForm.HeaderTextPartitionListenerFormat (+18 more)

### Community 216 - "Relay Binding Security"
Cohesion: 0.22
Nodes (25): ManagementRenameTests.ContextAndActionsRenameReflectTheActiveManagementPath(bool), ServiceBusHelper.ServiceBusHelper(WriteToLogDelegate), ServiceBusManagementClient.ServiceBusManagementClient(ServiceBusAdministrationClient, Uri), ManagementRenameTests.DirectRenameClickOnModernPathReturnsBeforeOpeningDialogOrAccessingSelection(), ServiceBusExplorer.Tests.Forms.ManagementRenameTests.FakeClient, ServiceBusHelperTest.GetAddressRelativeToNamespace_AbsoluteUriNotUnderNamespace_ReturnsLastSegment(), ServiceBusHelperTest.GetAddressRelativeToNamespace_AbsoluteUriNotUnderNamespaceTrailingSlash_ReturnsLastSegmentWithTrailingSlash(), ServiceBusHelperTest.GetAddressRelativeToNamespace_AbsoluteUriUnderNamespaceTrailingSlash_ReturnsRelativePathWithTrailingSlash() (+17 more)

### Community 217 - "Listener Message Inspection"
Cohesion: 0.12
Nodes (2): FilterForm, ServiceBusExplorer.Forms

### Community 218 - "Topic Receiver Settlement Options"
Cohesion: 0.11
Nodes (9): btnSave_Click(), btnSubmit_Click(), BuildMessageForResubmission(), CreateDeadLetterMessageHandler(), CreateSelectEntityForm(), GetSourceSequenceForRemoval(), MessageForm, ServiceBusExplorer.Forms (+1 more)

### Community 219 - "Upstream Release Version Tests"
Cohesion: 0.15
Nodes (2): ServiceBusExplorer.Tests.Forms, ThemeRegressionTests

### Community 220 - "Popup Combo Box"
Cohesion: 0.08
Nodes (6): FailingBatchInspector, FailingInspector, FailingReceiver, FailingSender, ServiceBusExplorer.Tests.Helpers, ServiceBusTransactionProgressTests

### Community 221 - "Subscription Test Timeouts"
Cohesion: 0.16
Nodes (1): SessionListenerLifecycleTests

### Community 222 - "Framework Compatibility Probe"
Cohesion: 0.08
Nodes (20): Service Bus Explorer Chocolatey package, Automatic text normalization, Build outputs ignore rules, Graphify local state ignore rules, Local agent skills ignore rules, Local Squad files ignore rules, Restored dependency packages ignore rules, Visual Studio workspace ignore rules (+12 more)

### Community 223 - "Clipboard Viewer Dialog"
Cohesion: 0.12
Nodes (3): Control, CustomTrackBar, ServiceBusExplorer.Controls

### Community 224 - "Event Grid Topic Creation"
Cohesion: 0.09
Nodes (11): ServiceBusExplorer.Controls, ServiceBusExplorer.Controls, ServiceBusExplorer.Controls, ServiceBusExplorer.Controls, ServiceBusExplorer.Controls, LocalHelper, Program, Helper (+3 more)

### Community 225 - "Connection Filter Expressions"
Cohesion: 0.20
Nodes (25): PropertyFlags.All, PropertyStateFlagsAttribute.PropertyStateFlagsAttribute(), PropertyStateFlagsAttribute.PropertyStateFlagsAttribute(PropertyFlags), PropertyFlags.Default, CustomPropertyDescriptor.Description, CustomPropertyDescriptor.DisplayName, PropertyFlags.ExclusiveStandardValues, PropertyFlags.ExpandIEnumerable (+17 more)

### Community 226 - "Queue Dead-letter Message Display"
Cohesion: 0.20
Nodes (24): AuthorizationRuleWrapper.AuthorizationRule, ServiceBusExplorer.Helpers.AuthorizationRuleWrapper, AuthorizationRuleWrapper.claimType, AuthorizationRuleWrapper.ClaimType, AuthorizationRuleWrapper.claimValue, AuthorizationRuleWrapper.ClaimValue, AuthorizationRuleWrapper.CreatedTime, AuthorizationRuleWrapper.AuthorizationRuleWrapper(AuthorizationRule) (+16 more)

### Community 227 - "Queue Receiver Settlement Options"
Cohesion: 0.13
Nodes (25): CollectionEditorForm.bindingSource, CollectionEditorForm.btnCancel, CollectionEditorForm.btnCancel_Click(object, EventArgs), CollectionEditorForm.btnOk_Click(object, EventArgs), CollectionEditorForm.btnOk, CollectionEditorForm.button_MouseEnter(object, EventArgs), CollectionEditorForm.button_MouseLeave(object, EventArgs), CollectionEditorForm.CalculateColumnWidth() (+17 more)

### Community 228 - "Subscription Receiver Settlement Options"
Cohesion: 0.19
Nodes (25): ServiceBusNotificationHub.CreateNotificationHub(NotificationHubDescription), ServiceBusNotificationHub.ServiceBusNotificationHub(ServiceBusNamespace, NamespaceManager, NamespaceManager), ServiceBusHelperEventArgs.ServiceBusHelperEventArgs(), ServiceBusHelperEventArgs.ServiceBusHelperEventArgs(dynamic, EntityType), ServiceBusNotificationHub.DeleteNotificationHub(string), ServiceBusNotificationHub.DeleteNotificationHub(NotificationHubDescription), ServiceBusNotificationHub.DeleteNotificationHubs(IEnumerable<string>), ServiceBusRelay.DeleteRelay(string) (+17 more)

### Community 229 - "Entity Message Counts"
Cohesion: 0.14
Nodes (25): ApplyColor(), changeStatusQueue_Click(), CreateEventHubConsumerGroupNode(), CreateEventHubConsumerGroups(), CreateEventHubPartitionNode(), CreateEventHubPartitions(), CreateEventHubSubTree(), CreateNode() (+17 more)

### Community 230 - "Tree Node Color Rules"
Cohesion: 0.11
Nodes (25): ApplyTreeViewFilter(), connectUsingEntraToolStripMenuItem_Click(), connectUsingSASToolStripMenuItem_Click(), DeleteNode(), GetServiceBusNamespaceSettingsFromConfiguration(), GetServiceBusNamespacesFromConfiguration(), InitializeDashboard(), InvalidateTreeViewFilter() (+17 more)

### Community 231 - "Subscription Refresh Ordering Tests"
Cohesion: 0.09
Nodes (4): Client, Helper, ListenerResubmissionTests, ServiceBusExplorer.Tests.Helpers

### Community 232 - "Calendar Cell Editing"
Cohesion: 0.10
Nodes (2): ServiceBusExplorer.UIHelpers.Theming, ThemeManager

### Community 233 - "Queue Session Browser"
Cohesion: 0.20
Nodes (23): OnOffDeviceEventDataGenerator.AlertPercentage, OnOffDeviceEventDataGenerator.AlertPercentageDescription, OnOffDeviceEventDataGenerator.AlertState, OnOffDeviceEventDataGenerator.AlertStateDescription, OnOffDeviceEventDataGenerator.City, OnOffDeviceEventDataGenerator.CityDescription, OnOffDeviceEventDataGenerator.Country, OnOffDeviceEventDataGenerator.CountryDescription (+15 more)

### Community 234 - "Enum Resource Attributes"
Cohesion: 0.18
Nodes (24): SortableBindingList<T>.ApplySortCore(PropertyDescriptor, ListSortDirection), PropertyComparer<T>.Compare(T, T), PropertyComparer<T>.comparer, SortableBindingList<T>.comparers, PropertyComparer<T>.PropertyComparer(PropertyDescriptor, ListSortDirection), SortableBindingList<T>.SortableBindingList(), SortableBindingList<T>.SortableBindingList(IEnumerable<T>), SortableBindingList<T>.FindCore(PropertyDescriptor, object) (+16 more)

### Community 235 - "Queue Status Dialog"
Cohesion: 0.18
Nodes (24): PublishEventForm.btnCancel, PublishEventForm.btnCancel_Click(object, EventArgs), PublishEventForm.btnSubmit, PublishEventForm.btnSubmit_Click(object, EventArgs), PublishEventForm.components, PublishEventForm.PublishEventForm(WriteToLogDelegate), PublishEventForm.Dispose(bool), PublishEventForm.EventInfo (+16 more)

### Community 236 - "Date and Time Dialog"
Cohesion: 0.11
Nodes (5): NativeWindow, InputBorderWindow, ServiceBusExplorer.UIHelpers.Theming, TabWindow, ThemeNativeMethods

### Community 237 - "Dictionary Property Descriptors"
Cohesion: 0.14
Nodes (3): EntityTarget, MainForm, ServiceBusExplorer.Forms

### Community 239 - "Producer Cleanup Ordering Tests"
Cohesion: 0.26
Nodes (23): TreeViewFilterHelper.ApplyFilter(TreeNodeCollection, string), TreeViewFilterHelperTests.BuildTree(), TreeViewFilterHelper.childSnapshot, TreeViewFilterHelper.Clear(), TreeViewFilterHelperTests.EmptyFilter_AllNodesVisible(), TreeViewFilterHelper.filterApplied, TreeViewFilterHelper.FilterChildNodes(TreeNode, string), TreeViewFilterHelperTests.FilterChildThenClear_NestedChildrenRestored() (+15 more)

### Community 240 - "Event Hub Checkpoint Fixture"
Cohesion: 0.24
Nodes (23): CustomSortOrder.AscendingById, CustomSortOrder.AscendingByName, CustomPropertyDescriptor.Category, ServiceBusExplorer.UIHelpers.CategorySorter, DynamicCustomTypeDescriptor.categorySortOrder, DynamicCustomTypeDescriptor.CategorySortOrder, PropertySorter.Compare(CustomPropertyDescriptor, CustomPropertyDescriptor), CategorySorter.Compare(CustomPropertyDescriptor, CustomPropertyDescriptor) (+15 more)

### Community 241 - "Installed Version Comparison"
Cohesion: 0.16
Nodes (23): UploadCertificateForm.btnCancel, UploadCertificateForm.btnCancel_Click(object, EventArgs), UploadCertificateForm.btnOk, UploadCertificateForm.btnOk_Click(object, EventArgs), UploadCertificateForm.btnOpenFileDialog_Click(object, EventArgs), UploadCertificateForm.btnOpenFileDialog, UploadCertificateForm.button_MouseEnter(object, EventArgs), UploadCertificateForm.button_MouseLeave(object, EventArgs) (+15 more)

### Community 242 - "Entra Tenant Options"
Cohesion: 0.16
Nodes (23): ContainerForm.BtnCancelOnClick(object, EventArgs), ContainerForm.ContainerForm(ServiceBusHelper, MainForm, FormTypeEnum, QueueInfo), LogTraceListener.LogTraceListener(WriteToLogDelegate, string), ContainerForm.ContainerForm(ServiceBusHelper, MainForm, FormTypeEnum, TopicInfo, List<SubscriptionInfo>), LogTraceListener.LogTraceListener(WriteToLogDelegate), LogTraceListener.Fail(string), ServiceBusExplorer.Enums.FormTypeEnum, ContainerForm.HeaderTextQueueListenerFormat (+15 more)

### Community 243 - "Time Filter Criteria"
Cohesion: 0.09
Nodes (23): TestSubscriptionControl.checkBoxEnableReceiverLogging, TestSubscriptionControl.checkBoxEnableReceiverLogging_CheckedChanged(object, EventArgs), TestSubscriptionControl.checkBoxReceiverCommitTransaction, TestSubscriptionControl.checkBoxReceiverUseTransaction, TestSubscriptionControl.checkBoxReceiverUseTransaction_CheckedChanged(object, EventArgs), TestSubscriptionControl.checkBoxReceiverVerboseLogging, TestSubscriptionControl.DefaulReceiveBatchSize, TestSubscriptionControl.DefaultReceiverTaskCount (+15 more)

### Community 244 - "Time Filter Parsing"
Cohesion: 0.09
Nodes (9): Inspector, StreamSenderInspector, StringInspector, FailedInspector, HeaderCloneInspector, SecondRowInspector, IBrokeredMessageInspector, Inspector (+1 more)

### Community 245 - "Filter Dialog Controls"
Cohesion: 0.15
Nodes (4): BrokerIdentity, ReceivedBody, ServiceBusExplorer.Helpers, ServiceBusReceivedMessageAdapter

### Community 246 - "Notification Delivery Logging"
Cohesion: 0.16
Nodes (2): EventGridExplorerLibrary, EventGridFilterFactory

### Community 247 - "Topic Test Graph Layout"
Cohesion: 0.10
Nodes (11): EventDataMessage, ServiceBusExplorer.Abstractions, OnOffDeviceEvent, OnOffDeviceEventDataGenerator, ServiceBusExplorer.Helpers, ServiceBusExplorer.Helpers, ThresholdDeviceEvent, ThresholdDeviceEventDataGenerator (+3 more)

### Community 248 - "Pilot Editor Concurrency Tests"
Cohesion: 0.10
Nodes (22): MainForm.AddImportAndSeparatorMenuItems(ICollection<ToolStripItem>), MainForm.CreateFileName(string), MainForm.EntitiesExported, MainForm.EntitiesFileNameFormat, MainForm.EntitiesImported, MainForm.EntityFileNameFormat, MainForm.ExportEntities(List<IExtensibleDataObject>, string, string), MainForm.importEntity_Click(object, EventArgs) (+14 more)

### Community 249 - "Container Window Sizing"
Cohesion: 0.19
Nodes (22): ThemeNativeMethods.ApplyCaption(Form, bool), ThemeNativeMethods.ApplyCaption(Form, bool, Func<nint, int, int, int>), ThemeManager.ContextMenuChanged(object, EventArgs), ThemeNativeMethods.InputBorderWindow.control, ThemeManager.ControlHandleCreated(object, EventArgs), ThemeManager.CreateState(Control), ThemeNativeMethods.InputBorderWindow.InputBorderWindow(Control), ThemeNativeMethods.InputBorderWindow.Dispose() (+14 more)

### Community 250 - "Event Hub Management Operations"
Cohesion: 0.19
Nodes (22): HeaderPanel.components, HeaderPanel.HeaderPanel(), HeaderPanel.Dispose(bool), HeaderPanel.DrawBorder(Graphics), HeaderPanel.DrawHeader(Graphics), HeaderPanel.DrawIcon(Graphics), HeaderPanel.DrawText(Graphics), HeaderPanel.HeaderColor1 (+14 more)

### Community 251 - "Queue Test Graph Layout"
Cohesion: 0.21
Nodes (22): JsonSerializerHelper.Deserialize<T>(Stream), JsonSerializerHelper.Deserialize<T>(string), JsonSerializerHelper.DeserializeObject<T>(string, JsonSerializerSettings), MessageSerializationHelper.GetProperties(Type), JsonSerializerHelper.Indent(string), JsonSerializerHelperTest.IndentJson_ValueHasTypeHandling_ReturnsIndentedStringWithTypeHandling(), JsonSerializerHelperTest.IndentJson_ValueIsJson_DoesNotChangeDateFormat(), JsonSerializerHelperTest.IndentJson_ValueIsJson_ReturnsIndentedString() (+14 more)

### Community 252 - "Event Batch Retry Tests"
Cohesion: 0.09
Nodes (2): ServiceBusExplorer.Tests.Helpers, ServiceBusNamespaceEntraTests

### Community 253 - "Message Text Encoding"
Cohesion: 0.13
Nodes (21): ContainerForm.AsyncWriteToLog(), ContainerForm.cancellationTokenSource, ContainerForm.Clear(), ContainerForm.clearAllToolStripMenuItem_Click(object, EventArgs), ContainerForm.clearLog_Click(object, EventArgs), ContainerForm.clearSelectedToolStripMenuItem_Click(object, EventArgs), ContainerForm.copyAllToolStripMenuItem_Click(object, EventArgs), ContainerForm.copySelectedToolStripMenuItem_Click(object, EventArgs) (+13 more)

### Community 254 - "Explorer Resource Strings"
Cohesion: 0.12
Nodes (21): TestSubscriptionControl.blockingCollection, TestSubscriptionControl.CancelActionsCoreAsync(), WorkerOperationDrain.Complete(Action, Action<Exception>, Action), TestSubscriptionControl.controlHelper, TestSubscriptionControl.TestSubscriptionControl(MainForm, WriteToLogDelegate, Func<Task>, Action, ServiceBusHelper, SubscriptionWrapper), TestSubscriptionControl.disposalReady, TestSubscriptionControl.disposalStarted, TestSubscriptionControl.Dispose(bool) (+13 more)

### Community 255 - "Calendar Grid Columns"
Cohesion: 0.19
Nodes (21): TestRelayControl.btnOpenFile_Click(object, EventArgs), TestEventHubControl.cboEventDataGeneratorType_SelectedIndexChanged(object, EventArgs), TestControlHelper.CloseClients(List<ServiceBusClient>, Action<Exception>), TestRelayControl.controlHelper, TestRelayControl.CreateTokenProvider(), TestRelayControl.TestRelayControl(MainForm, WriteToLogDelegate, Func<Task>, Action, RelayDescription, ServiceBusHelper), TestControlHelper.TestControlHelper(MainForm, WriteToLogDelegate, Func<Task>, Action, ServiceBusHelper), TestControlHelper.ExceptionFormat (+13 more)

### Community 256 - "Worker Delay Cancellation Tests"
Cohesion: 0.15
Nodes (21): HandleEventGridTopicControl.components, HandleEventGridTopicControl.ConfigureReadUserInterface(string), HandleEventGridTopicControl.HandleEventGridTopicControl(NamespaceTopicResource, string), HandleEventGridTopicControl.Dispose(bool), HandleEventGridTopicControl.EventRetentionInDays, ServiceBusExplorer.Controls.HandleEventGridTopicControl, HandleEventGridTopicControl.Id, HandleEventGridTopicControl.InputSchema (+13 more)

### Community 257 - "Event Hub Partition Lookup"
Cohesion: 0.12
Nodes (18): MonitorState.Critical, MonitorRule.Critical, MonitorRuleList.MonitorRuleList(IEnumerable<MonitorRule>), MonitorRuleList.MonitorRuleList(int), MonitorRule.Current, MonitorRule.Entity, MonitorRule.Monitor, ServiceBusExplorer.UIHelpers.MonitorRule (+10 more)

### Community 258 - "Partition Listener Logging Tests"
Cohesion: 0.21
Nodes (2): MainSettingsThemeTests, ServiceBusExplorer.Tests.Helpers

### Community 259 - "Partition Metadata Concurrency Tests"
Cohesion: 0.10
Nodes (5): Client, Receiver, ServiceBusExplorer.Tests.Helpers, TransactionalOperation, IEnlistmentNotification

### Community 260 - "Queue Test Worker Options"
Cohesion: 0.13
Nodes (14): CreateAdministrationClient(), CreateBrokeredMessageTemplate(), CreateEventDataTemplate(), CreateServiceBusEntity(), GetAdministrationConnectionString(), GetEncoding(), GetLegacyEntity(), GetSessionTestFactory() (+6 more)

### Community 261 - "Event Grid Publish Endpoint"
Cohesion: 0.11
Nodes (2): ServiceBusExplorer.Tests.Helpers, ServiceBusHelperTest

### Community 262 - "Custom Message Headers"
Cohesion: 0.12
Nodes (5): PilotEditorAndConnectionTests, QueueSettingsClient, RecordingListenerClient, RecordingProcessor, ServiceBusProcessor

### Community 263 - "Color Mixing and Opacity"
Cohesion: 0.17
Nodes (2): NotificationHubReviewRegressionTests, ServiceBusExplorer.Tests

### Community 264 - "Application Configuration Dictionaries"
Cohesion: 0.12
Nodes (12): String resource, ServiceBusExplorerResources.BulkPurgeStrategy_ConfirmationMessage_All, ServiceBusExplorerResources.BulkPurgeStrategy_ConfirmationMessage_DeadletteredMessages, ServiceBusExplorerResources.BulkPurgeStrategy_ConfirmationMessage_Messages, System.Diagnostics.CodeAnalysis.SuppressMessage, Microsoft.Azure.ServiceBusExplorer.Helpers.ConnectionStringHelper, ConnectionStringHelper.EntityPathRegex, ConnectionStringHelper.IsEntitySpecific(string) (+4 more)

### Community 265 - "Copy Message Body Button"
Cohesion: 0.16
Nodes (17): ClipboardForm.pictureBox1.Image, ClipboardForm.$this.Icon, ClipboardForm.btnCancel, ClipboardForm.btnCancel_Click(object, EventArgs), ClipboardForm.btnCopy_Click(object, EventArgs), ClipboardForm.btnCopy, ClipboardForm.button_MouseEnter(object, EventArgs), ClipboardForm.button_MouseLeave(object, EventArgs) (+9 more)

### Community 266 - "Subscription Test Shutdown"
Cohesion: 0.13
Nodes (3): Popup, ServiceBusExplorer.Controls, ToolStripDropDown

### Community 267 - "Partition Listener Grid Layout"
Cohesion: 0.15
Nodes (20): SimpleSite.AddService<T>(T), SimpleSite.Component, SimpleSite.container, SimpleSite.DesignMode, DynamicCustomTypeDescriptor.GetSite(), SimpleSite.Name, PropertyValueUIService.notifyHandler, ServiceBusExplorer.UIHelpers.PropertyValueUIService (+12 more)

### Community 268 - "Scheduled Message Cancellation"
Cohesion: 0.24
Nodes (19): SessionBrowsingTests.Client.Browse(string, string, CancellationToken), SessionBrowsingTests.BrowseRoutesWithoutAcceptingSessionsAndDisposesClient(string), SessionBrowsingTests.Client.Cancel, SessionBrowsingTests.CancellationDoesNotReturnPartialResults(), ServiceBusExplorer.Tests.Helpers.SessionBrowsingTests.Client, SessionBrowsingTests.Client.DisposeAsync(), SessionBrowsingTests.Client.Disposed, SessionBrowsingTests.Client.Entity (+11 more)

### Community 269 - "Property Grid Category Identifiers"
Cohesion: 0.16
Nodes (20): HandleEventGridNamespaceControl.components, HandleEventGridNamespaceControl.ConfigureReadUserInterface(), HandleEventGridNamespaceControl.HandleEventGridNamespaceControl(EventGridNamespaceResource), HandleEventGridNamespaceControl.Dispose(bool), HandleEventGridNamespaceControl.eventGridNamespace, ServiceBusExplorer.Controls.HandleEventGridNamespaceControl, HandleEventGridNamespaceControl.Id, HandleEventGridNamespaceControl.listView_DrawColumnHeader(object, DrawListViewColumnHeaderEventArgs) (+12 more)

### Community 270 - "Listener Shutdown Failure Tests"
Cohesion: 0.11
Nodes (9): PropertyComparer, ServiceBusExplorer.Helpers, IComparer, CategorySorter, ServiceBusExplorer.UIHelpers, PropertySorter, ServiceBusExplorer.UIHelpers, ServiceBusExplorer.UIHelpers (+1 more)

### Community 271 - "Test Window Hosting"
Cohesion: 0.10
Nodes (7): PendingClient, Client, BatchClient, Client, DeadLetterClient, PartialClient, ServiceBusClient

### Community 272 - "Message Resubmission Destination Tests"
Cohesion: 0.16
Nodes (20): AttemptToReadByteArrayBody(), CreateMessageForApiReceiver(), CreateMessageForWcfReceiver(), DecompressAsString(), DisposeReplayResourceAsync(), GetEventHubAsync(), GetMessageText(), GetReplayAddress() (+12 more)

### Community 273 - "Native Tab Window Theming"
Cohesion: 0.18
Nodes (2): ServiceBusExplorer.UIHelpers.Theming, ThemeManager

### Community 274 - "Popup Size Constraints"
Cohesion: 0.14
Nodes (2): HandleRuleControl, ServiceBusExplorer.Controls

### Community 275 - "Windows Header Panel"
Cohesion: 0.22
Nodes (19): ThemeRegressionTests.Apply_RejectsBackgroundCallsForRegisteredHandlelessControls(), ThemeRegressionTests.ButtonBaseForegroundEnforcement_PreservesWarningSemanticColors(), ThemeRegressionTests.ColorSwatchText_ChoosesTheHigherContrastColorIncludingTheCrossover(int, bool), ThemeRegressionTests.Contrast(Color, Color), ThemeRegressionTests.CreateChart(), ThemeRegressionTests.FindControl<T>(Control, string), ThemeRegressionTests.InvokePrivateMethod(object, string), ThemeRegressionTests.Luminance(Color) (+11 more)

### Community 276 - "IoT Hub Endpoint Validation"
Cohesion: 0.14
Nodes (19): TestEventHubControl.blockingCollection, TestEventHubControl.btnCancel_Click(object, EventArgs), TestEventHubControl.CancelActions(), TestEventHubControl.Dispose(bool), EventHubClientCleanup.DisposeConsumerAfterReadersAsync(EventHubConsumerClient, IEnumerable<Task>), EventHubClientCleanup.DisposeProducersAsync(IEnumerable<EventHubProducerClient>), ServiceBusExplorer.UIHelpers.EventHubClientCleanup, TestEventHubControl.eventHubClientCollection (+11 more)

### Community 277 - "Windows Phone Notification XML"
Cohesion: 0.20
Nodes (19): ServiceBusExplorer.Helpers.BrokeredMessageTemplate, BrokeredMessageTemplate.CData, BrokeredMessageTemplate.content, BrokeredMessageTemplate.ContentType, BrokeredMessageTemplate.CorrelationId, ServiceBusHelper.CreateBrokeredMessageTemplate(BrokeredMessageTemplate), BrokeredMessageTemplate.BrokeredMessageTemplate(), BrokeredMessageTemplate.ForcePersistence (+11 more)

### Community 278 - "Entity Scoped SAS Authentication"
Cohesion: 0.18
Nodes (19): ChangeStatusForm.btnCancel, ChangeStatusForm.btnCancel_Click(object, EventArgs), ChangeStatusForm.btnOk, ChangeStatusForm.btnOk_Click(object, EventArgs), ChangeStatusForm.button_MouseEnter(object, EventArgs), ChangeStatusForm.button_MouseLeave(object, EventArgs), ServiceBusExplorer.Forms.ChangeStatusForm, ChangeStatusForm.components (+11 more)

### Community 279 - "XML Object Serialization"
Cohesion: 0.22
Nodes (19): TestRelayControl.BuildBindingTreeView(object, string, TreeNode, int), DynamicCustomTypeDescriptor.CreateProperty(string, Type, object, int, params Attribute[]), DynamicCustomTypeDescriptor.DynamicCustomTypeDescriptor(ICustomTypeDescriptor, object), CustomTypeDescriptionProvider.CustomTypeDescriptionProvider(TypeDescriptionProvider, ICustomTypeDescriptor), ServiceBusExplorer.Helpers.CustomTypeDescriptionProvider, CustomTypeDescriptionProvider.customTypeDescriptor, ServiceBusExplorer.UIHelpers.DynamicCustomTypeDescriptor, DynamicCustomTypeDescriptor.GetProperties(Attribute[]) (+11 more)

### Community 280 - "Message Syntax Detection"
Cohesion: 0.15
Nodes (19): AddImportAndSeparatorMenuItems(), createEntity_Click(), duplicateQueueMenuItem_Click(), duplicateSubscriptionMenuItem_Click(), FormatAbsolutePathForEdit(), HandleNodeMouseClick(), serviceBusTreeView_NodeMouseClick(), ShowConsumerGroup() (+11 more)

### Community 281 - "Pilot Add-in Compatibility Probe"
Cohesion: 0.25
Nodes (1): ServiceBusDataPlaneCompatibilityTests

### Community 283 - "Threshold Device Messages"
Cohesion: 0.25
Nodes (18): ReleaseInfo.Body, ReleaseInfo.ReleaseInfo(Uri, Version, string, Uri), VersionProviderTests.GetKnownReleaseVersion_InvalidMetadataLogsAndReturnsUnknown(string), VersionProviderTests.GetKnownReleaseVersion_MissingMetadataLogsAndReturnsUnknown(), VersionProviderTests.GetKnownReleaseVersion_ReadsUpstreamMetadataInsteadOfTheForkVersion(), VersionProviderTests.GetKnownReleaseVersionMethod, VersionProviderTests.IsLatest(Version, ReleaseInfo), VersionProviderTests.IsLatestVersion_ComparesUpstreamBaselineWithLatestUpstreamRelease(string, string, bool) (+10 more)

### Community 284 - "On-Off Device Messages"
Cohesion: 0.20
Nodes (18): HandleSubscriptionControl.btnCopyDeadletterBody, HandleSubscriptionControl.btnCopyMessageBody, SessionStateView.canDisplay, SessionStateView.SessionStateView(Action<string>, Action<Exception>, Func<bool>), HandleSubscriptionControl.HandleSubscriptionControl(WriteToLogDelegate, ServiceBusHelper, SubscriptionWrapper, bool), SessionStateView.display, HandleSubscriptionControl.duplicateExistingSubscription, HandleSubscriptionControl.grouperDeadletterText (+10 more)

### Community 285 - "Queue Test Tab Drawing"
Cohesion: 0.24
Nodes (18): ServiceBusQueue.CreateQueue(QueueInfo), ServiceBusQueue.ServiceBusQueue(ServiceBusNamespace, ServiceBusManagementClient), ServiceBusQueue.DeleteQueue(QueueInfo), ServiceBusQueue.DeleteQueue(string), ServiceBusQueue.DeleteQueues(IEnumerable<string>), ServiceBusQueue.GetQueue(string), ServiceBusQueue.GetQueues(string, int), ServiceBusQueue.GetQueueUsingEntityPath(int) (+10 more)

### Community 286 - "Topic Test Tab Drawing"
Cohesion: 0.12
Nodes (8): FakeClient, ManagementRenameTests, ServiceBusExplorer.Tests.Forms, DlqCloneInspector, DuplicateDetectionProbe, ServiceBusConnectionSettingsCollection, ServiceBusExplorer.Tests.Forms, ServiceBusAdministrationClient

### Community 287 - "WCF Envelope Retargeting"
Cohesion: 0.11
Nodes (8): Sender, ManualWorkerThinkTimeTests, Receiver, Sender, ServiceBusExplorer.Tests.Helpers, Sender, Sender, ServiceBusSender

### Community 288 - "Legacy JWT Compatibility Tests"
Cohesion: 0.13
Nodes (1): SessionReadinessTests

### Community 289 - "Vendored Text Editor"
Cohesion: 0.15
Nodes (2): HandlePartitionControl, ServiceBusExplorer.Controls

### Community 290 - "Topic Test Generator Selection"
Cohesion: 0.21
Nodes (4): BrowserHelper, ServiceBusExplorer.Tests.Controls, SessionBrowserCollection, SessionBrowserControlTests

### Community 291 - "Queue Test Generator Selection"
Cohesion: 0.35
Nodes (17): ServiceBusManagementClientTests.OfflineHandler.Addresses, ServiceBusManagementClientTests.AdministrationSignsTheConfiguredAudience(string, string), ServiceBusManagementClientTests.AdministrationUsesTheCorrectProtocolAndListener(string, string, string, int), ServiceBusManagementClientTests.BrokerExpressFlagSurvivesExportAndRejectsRestoreBeforeMutation(bool), ServiceBusManagementClientTests.CloudHost, ServiceBusManagementClientTests.OfflineHandler.OfflineHandler(string), ServiceBusManagementClientTests.EntityAudienceCannotNormalizeToTheNamespace(string), ServiceBusManagementClientTests.EntitySasRenewsOnEachRequestWithoutChangingItsAudience() (+9 more)

### Community 292 - "Options Tab Title Drawing"
Cohesion: 0.23
Nodes (17): CustomBorderStyle.Adjust, CustomBorderStyle.Bump, ServiceBusExplorer.Controls.CustomBorderStyle, CustomBorderStyle.Dashed, CustomBorderStyle.Dotted, CustomTrackBar.DrawBorder(Graphics), CustomBorderStyle.Etched, CustomBorderStyle.Flat (+9 more)

### Community 293 - "Registration View Projection Tests"
Cohesion: 0.40
Nodes (16): EventHubSendCancellationTests.AlreadyCanceledSenderDoesNotSend(bool), EventHubSendCancellationTests.Producer.Calls, EventHubSendCancellationTests.CancellationAfterAcknowledgmentPreventsLaterPartitionGroups(), EventHubSendCancellationTests.CancellationDuringRetryBackoffDoesNotRetry(bool), EventHubSendCancellationTests.CancellationInterruptsInFlightSdkSend(bool), EventHubSendCancellationTests.CancellationInterruptsLongThinkTime(bool), EventHubSendCancellationTests.CompletesPromptly(Task), ServiceBusExplorer.Tests.Helpers.EventHubSendCancellationTests (+8 more)

### Community 294 - "Relay Test Request Examples"
Cohesion: 0.54
Nodes (16): NotificationHubRegistrationRequestTests.TestView.Applied, NotificationHubRegistrationRequestTests.FailedLatestRefreshDoesNotAllowSupersededFirstPageToCommit(), NotificationHubRegistrationRequestTests.FailedLatestSelectionPreservesTheCommittedViewAndQuery(), NotificationHubRegistrationRequestTests.Query.Initial, NotificationHubRegistrationRequestTests.LatestSelectionDoesNotCommitWhenPageProjectionFails(), NotificationHubRegistrationRequestTests.TestView.Loads, NotificationHubRegistrationRequestTests.NewFirstPageRefreshFollowsPendingSelectionAndDiscardsEarlierResponse(bool), NotificationHubRegistrationRequestTests.NewResponse() (+8 more)

### Community 295 - "Device Event Payload Formats"
Cohesion: 0.21
Nodes (17): NewVersionAvailableForm.blogLinkLabel_LinkClicked(object, LinkLabelLinkClickedEventArgs), NewVersionAvailableForm.components, NewVersionAvailableForm.NewVersionAvailableForm(), NewVersionAvailableForm.Dispose(bool), NewVersionAvailableForm.InitializeComponent(), NewVersionAvailableForm.label2, NewVersionAvailableForm.labelLatestVersion, NewVersionAvailableForm.labelReleaseInfo (+9 more)

### Community 296 - "String to Memory Stream"
Cohesion: 0.28
Nodes (17): ServiceBusSubscription.CreateSubscription(TopicInfo, SubscriptionInfo, RuleInfo), ServiceBusSubscription.CreateSubscription(TopicInfo, SubscriptionInfo), ServiceBusSubscription.ServiceBusSubscription(ServiceBusNamespace, ServiceBusManagementClient), ServiceBusSubscription.DeleteSubscriptions(IEnumerable<SubscriptionInfo>), ServiceBusSubscription.EntityType, ServiceBusSubscription.GetSubscription(string, string), ServiceBusSubscription.GetSubscriptions(TopicInfo, string), ServiceBusSubscription.GetSubscriptions(string) (+9 more)

### Community 297 - "Basic HTTP Relay Binding"
Cohesion: 0.13
Nodes (6): DeflateEventDataInspector, ServiceBusExplorer.Helpers, Inspector, PartitionInspectorTests, ServiceBusExplorer.Tests.Helpers, IEventDataInspector

### Community 298 - "Relay Connection Status Behavior"
Cohesion: 0.12
Nodes (9): OnOffDeviceBrokeredMessageGenerator, OnOffDeviceMessage, ServiceBusExplorer.Helpers, ServiceBusExplorer.Helpers, ThresholdDeviceBrokeredMessageGenerator, ThresholdDeviceMessage, IBrokeredMessageGenerator, Generator (+1 more)

### Community 299 - "HTTP Relay Transport"
Cohesion: 0.12
Nodes (5): QueueServiceBusPurger, ServiceBusExplorer.ServiceBus.Helpers, ServiceBusExplorer.ServiceBus.Helpers, TopicSubscriptionServiceBusPurger, ServiceBusPurger

### Community 300 - "HTTPS Relay Transport"
Cohesion: 0.15
Nodes (2): ServiceBusExplorer.Tests.Helpers, ServiceBusManagementMapperTests

### Community 301 - "Event Relay Binding"
Cohesion: 0.17
Nodes (1): ServiceBusManagementClientTests

### Community 302 - "One-Way Relay Binding"
Cohesion: 0.18
Nodes (2): MainForm, ServiceBusExplorer.Forms

### Community 303 - "TCP Relay Binding"
Cohesion: 0.20
Nodes (3): ServiceBusExplorer.Controls, StandardValueEditorUI, TagItem

### Community 304 - "One-Way Relay Transport"
Cohesion: 0.21
Nodes (15): ServiceBusExplorer.Utilities.Helpers.GitHubReleaseProvider.Asset, GitHubReleaseProvider.Release.Assets, GitHubReleaseProvider.Release.Body, GitHubReleaseProvider.Asset.BrowserDownloadUrl, GitHubReleaseProvider.Release.Draft, GitHubReleaseProvider.GetServiceBusClientLatestVersion(WriteToLogDelegate), ServiceBusExplorer.Utilities.Helpers.GitHubReleaseProvider, GitHubReleaseProvider.Release.HtmlUrl (+7 more)

### Community 305 - "Relay Service Registry Settings"
Cohesion: 0.27
Nodes (16): ServiceBusBindingHelper.BasePostfix, ServiceBusBindingHelper.bindingDictionary, ServiceBusBindingHelper.Bindings, ServiceBusBindingHelper.ServiceBusBindingHelper(), ServiceBusBindingHelper.GetRelayClientAuthenticationType(Binding), ServiceBusBindingHelper.IsOneWay(Binding), ServiceBusBindingHelper.modeDictionary, ServiceBusBindingHelper.ModeProperty (+8 more)

### Community 306 - "TCP Relay Transport"
Cohesion: 0.15
Nodes (16): ListenerControl.btnClear_Click(object, EventArgs), ListenerControl.containerForm, ListenerControl.grouperMessageCustomProperties_CustomPaint(PaintEventArgs), ListenerControl.grouperMessageCustomProperties, ListenerControl.grouperMessageCustomPropertiesWidth, ListenerControl.grouperMessageSystemProperties, ListenerControl.grouperMessageSystemProperties_CustomPaint(PaintEventArgs), ListenerControl.grouperMessageText_CustomPaint(PaintEventArgs) (+8 more)

### Community 307 - "Transport Client Endpoint Behavior"
Cohesion: 0.18
Nodes (16): TestTopicControl.cboReceivedMode, TestTopicControl.cboReceivedMode_SelectedIndexChanged(object, EventArgs), TestTopicControl.cboReceiverInspector, TestTopicControl.cboSubscriptions, TestTopicControl.checkBoxCompleteReceive, TestTopicControl.checkBoxDeferMessage, TestTopicControl.checkBoxDeferMessage_CheckedChanged(object, EventArgs), TestTopicControl.checkBoxMoveToDeadLetter (+8 more)

### Community 308 - "Web HTTP Relay Binding"
Cohesion: 0.38
Nodes (16): UpstreamReleaseVersionTests.Commit(), UpstreamReleaseVersionTests.UpstreamReleaseVersionTests(), UpstreamReleaseVersionTests.Dispose(), UpstreamReleaseVersionTests.Git(string), UpstreamReleaseVersionTests.IgnoresNewerUpstreamReleasesNotInTheCurrentAncestry(), UpstreamReleaseVersionTests.IncludesAnnotatedUpstreamTags(), UpstreamReleaseVersionTests.initialCommit, UpstreamReleaseVersionTests.MissingUpstreamTagsReturnsUnknownInsteadOfTheForkVersion() (+8 more)

### Community 309 - "WS2007 HTTP Relay Binding"
Cohesion: 0.20
Nodes (16): PopupComboBox.components, PopupComboBox.PopupComboBox(), PopupComboBox.Dispose(bool), PopupComboBox.dropDown, PopupComboBox.DropDownControl, PopupComboBox.dropDownControl, PopupComboBox.DropDownHeight, PopupComboBox.DropDownWidth (+8 more)

### Community 310 - "WCF Messaging Binding"
Cohesion: 0.13
Nodes (16): TestSubscriptionControl.DefaultFilterExpression, TestSubscriptionControl.filter, TestSubscriptionControl.FilterExpressionIsNotValid, TestSubscriptionControl.prefetchCount, TestSubscriptionControl.PrefetchCountCannotBeNull, TestSubscriptionControl.receiverBatchSize, TestSubscriptionControl.ReceiverBatchSizeMustBeANumber, TestSubscriptionControl.receiverThinkTime (+8 more)

### Community 311 - "WCF Messaging Transport"
Cohesion: 0.17
Nodes (2): EventDataForm, ServiceBusExplorer.Forms

### Community 312 - "Community 312"
Cohesion: 0.24
Nodes (2): OptionFormThemeTests, ServiceBusExplorer.Tests.Forms

### Community 313 - "Community 313"
Cohesion: 0.24
Nodes (3): DeadLetterMessageHandler, DeletedDlqMessagesResult, ServiceBusExplorer.Helpers

### Community 314 - "Community 314"
Cohesion: 0.14
Nodes (4): Client, DestructiveReadRetentionTests, Reader, ServiceBusExplorer.Tests.Helpers

### Community 315 - "Community 315"
Cohesion: 0.13
Nodes (6): Wire, OfflineHandler, ServiceBusExplorer.Tests.Helpers, HttpMessageHandler, Handler, ServiceEditorCompatibilityTests

### Community 316 - "Community 316"
Cohesion: 0.33
Nodes (1): LegacyManagementIsolationTests

### Community 317 - "Community 317"
Cohesion: 0.19
Nodes (4): CloningInspector, InPlaceInspector, ServiceBusAmqpBodyTests, ServiceBusExplorer.Tests.Helpers

### Community 318 - "Community 318"
Cohesion: 0.13
Nodes (6): FakeTokenCredential, ObservingTokenCredential, NoLoginCredential, SavedConnectionScopeTests, ServiceBusExplorer.Pilot.Tests, TokenCredential

### Community 319 - "Community 319"
Cohesion: 0.15
Nodes (3): IAsyncDisposable, DesktopServiceBusConnection, ServiceBusExplorer.Helpers

### Community 322 - "Community 322"
Cohesion: 0.30
Nodes (15): AddIns, Program.Body, Program.LocalHelper.CreateServiceBusClient(bool), Program.LocalHelper.LocalHelper(), Program.Encoder, Program.Endpoint, Program.LocalHelper, Program.Main(string[]) (+7 more)

### Community 323 - "Community 323"
Cohesion: 0.20
Nodes (15): CreateEventGridTopicForm.btnCancel_Click(object, EventArgs), CreateEventGridTopicForm.btnCancel, CreateEventGridTopicForm.btnOk_Click(object, EventArgs), CreateEventGridTopicForm.btnOk, CreateEventGridTopicForm.components, ServiceBusExplorer.Forms.CreateEventGridTopicForm, CreateEventGridTopicForm.CreateEventGridTopicForm(WriteToLogDelegate), CreateEventGridTopicForm.Dispose(bool) (+7 more)

### Community 324 - "Community 324"
Cohesion: 0.17
Nodes (15): FilterForm.btnCancel_Click(object, EventArgs), FilterForm.btnClear_Click(object, EventArgs), FilterForm.btnOk_Click(object, EventArgs), ConnectForm.btnOpenQueueFilterForm_Click(object, EventArgs), ConnectForm.btnOpenSubscriptionFilterForm_Click(object, EventArgs), ConnectForm.btnOpenTopicFilterForm_Click(object, EventArgs), FilterForm.FilterForm(string, string), FilterForm.entity (+7 more)

### Community 325 - "Community 325"
Cohesion: 0.20
Nodes (15): TestQueueControl.cboReceivedMode, TestQueueControl.cboReceivedMode_SelectedIndexChanged(object, EventArgs), TestQueueControl.cboReceiverInspector, TestQueueControl.checkBoxCompleteReceive, TestQueueControl.checkBoxDeferMessage, TestQueueControl.checkBoxDeferMessage_CheckedChanged(object, EventArgs), TestQueueControl.checkBoxMoveToDeadLetter, TestQueueControl.checkBoxMoveToDeadLetter_CheckedChanged(object, EventArgs) (+7 more)

### Community 326 - "Community 326"
Cohesion: 0.20
Nodes (15): TestSubscriptionControl.cboReceivedMode, TestSubscriptionControl.cboReceivedMode_SelectedIndexChanged(object, EventArgs), TestSubscriptionControl.cboReceiverInspector, TestSubscriptionControl.checkBoxCompleteReceive, TestSubscriptionControl.checkBoxDeferMessage, TestSubscriptionControl.checkBoxDeferMessage_CheckedChanged(object, EventArgs), TestSubscriptionControl.checkBoxMoveToDeadLetter, TestSubscriptionControl.checkBoxMoveToDeadLetter_CheckedChanged(object, EventArgs) (+7 more)

### Community 327 - "Community 327"
Cohesion: 0.24
Nodes (1): MessageFormResubmissionTests

### Community 328 - "Community 328"
Cohesion: 0.19
Nodes (3): CheckpointFileCollection, EventHubCheckpointPersistenceTests, ServiceBusExplorer.Tests.Helpers

### Community 329 - "Community 329"
Cohesion: 0.13
Nodes (6): FailedInspector, Processor, ResubmitHelper, ServiceBusExplorer.Tests.Helpers, RecordingSessionProcessor, ServiceBusSessionProcessor

### Community 330 - "Community 330"
Cohesion: 0.32
Nodes (2): ServiceBusExplorer.Tests.Helpers, UpstreamReleaseVersionTests

### Community 331 - "Community 331"
Cohesion: 0.20
Nodes (2): ServiceBusExplorer.UIHelpers.Theming, ThemeManager

### Community 332 - "Community 332"
Cohesion: 0.21
Nodes (2): HeaderPanel, KIS.Controls.Windows

### Community 334 - "Community 334"
Cohesion: 0.41
Nodes (14): EntityMessageCounts.ActiveMessageCount, SubscriptionInfo.SubscriptionInfo(SubscriptionProperties, SubscriptionRuntimeProperties), EntityMessageCounts.DeadLetterMessageCount, ServiceBusExplorer.Helpers.EntityMessageCounts, TopicInfo.MessageCountDetails, MainForm.messageCountRetriever, SubscriptionInfo.Properties, ServiceBusManagementClient.ReadAllAsync<T>(AsyncPageable<T>, CancellationToken) (+6 more)

### Community 335 - "Community 335"
Cohesion: 0.40
Nodes (14): NodeColorInfo.ActiveMessageCountThreshold, NodeColorInfo.Color, NodeColorInfo.DeadLetterCountThreshold, NodeColorInfo.Format(), NodeColorInfo.FormatAll(IEnumerable<NodeColorInfo>), NodeColorInfo.IsLeaf, ServiceBusExplorer.Utilities.Helpers.NodeColorInfo, NodeColorInfo.Parse(string) (+6 more)

### Community 336 - "Community 336"
Cohesion: 0.52
Nodes (14): EventGridSubscriptionLoadsTests.applied, EventGridSubscriptionLoadsTests.EventGridSubscriptionLoadsTests(), EventGridSubscriptionLoadsTests.CurrentReadFailureLeavesPreviouslyAppliedSubscriptionsUnchanged(), ServiceBusExplorer.Tests.Helpers.EventGridSubscriptionLoadsTests, EventGridSubscriptionLoadsTests.failures, EventGridSubscriptionLoadsTests.LoadAsync(Task<string>), EventGridSubscriptionLoadsTests.loads, EventGridSubscriptionLoadsTests.LosingActiveConnectionRejectsPendingResult() (+6 more)

### Community 337 - "Community 337"
Cohesion: 0.19
Nodes (13): CalendarEditingControl.ApplyCellStyleToEditingControl(DataGridViewCellStyle), ServiceBusExplorer.Controls.CalendarEditingControl, CalendarEditingControl.EditingControlDataGridView, CalendarEditingControl.EditingControlFormattedValue, CalendarEditingControl.EditingControlRowIndex, CalendarEditingControl.EditingControlValueChanged, CalendarEditingControl.EditingControlWantsInputKey(Keys, bool), CalendarEditingControl.EditingPanelCursor (+5 more)

### Community 338 - "Community 338"
Cohesion: 0.19
Nodes (3): CustomTypeDescriptor, DynamicCustomTypeDescriptor, ServiceBusExplorer.UIHelpers

### Community 339 - "Community 339"
Cohesion: 0.16
Nodes (2): ContainerForm, ServiceBusExplorer.Forms

### Community 340 - "Community 340"
Cohesion: 0.22
Nodes (2): CreateEventGridSubscriptionForm, ServiceBusExplorer.Forms

### Community 341 - "Community 341"
Cohesion: 0.25
Nodes (2): ServiceBusExplorer.Tests.Helpers, TreeViewFilterHelperTests

### Community 342 - "Community 342"
Cohesion: 0.14
Nodes (3): ICustomTypeDescriptor, DictionaryPropertyGridAdapter, ServiceBusExplorer.UIHelpers

### Community 343 - "Community 343"
Cohesion: 0.16
Nodes (3): IServiceBusQueue, ServiceBusExplorer.WindowsAzure, ServiceBusQueue

### Community 344 - "Community 344"
Cohesion: 0.20
Nodes (3): TypeConverter, ServiceBusExplorer.UIHelpers, StandardValuesConverter

### Community 345 - "Community 345"
Cohesion: 0.19
Nodes (4): AsyncPageable, EnumerationClient, RuntimePages, ServiceBusExplorer.Tests.Helpers

### Community 346 - "Community 346"
Cohesion: 0.24
Nodes (3): EventGridControlPlaneClient, EventGridExplorerLibrary, IEventGridControlPlaneClient

### Community 347 - "Community 347"
Cohesion: 0.35
Nodes (2): NotificationHubEditorReloadTests, ServiceBusExplorer.Tests.Controls

### Community 349 - "Community 349"
Cohesion: 0.31
Nodes (12): EnumResourceAttribute.AssemblyFullName, EnumResourceAttribute.BaseName, EnumResourceAttribute.EnumResourceAttribute(string, string), EnumResourceAttribute.EnumResourceAttribute(string), ServiceBusExplorer.Helpers.EnumResourceAttribute, EnumResourceAttribute.Equals(object), EnumResourceAttribute.GetHashCode(), EnumResourceAttribute.KeyPrefix (+4 more)

### Community 350 - "Community 350"
Cohesion: 0.29
Nodes (13): ChangeQueueStatusForm.btnCancel, ChangeQueueStatusForm.btnCancel_Click(object, EventArgs), ChangeQueueStatusForm.btnOk, ChangeQueueStatusForm.btnOk_Click(object, EventArgs), ChangeQueueStatusForm.cbStatus, ServiceBusExplorer.Forms.ChangeQueueStatusForm, ChangeQueueStatusForm.components, ChangeQueueStatusForm.ChangeQueueStatusForm(EntityStatus) (+5 more)

### Community 351 - "Community 351"
Cohesion: 0.19
Nodes (13): DateTimeForm.btnCancel, DateTimeForm.btnCancel_Click(object, EventArgs), DateTimeForm.btnOk, DateTimeForm.btnOk_Click(object, EventArgs), DateTimeForm.button_MouseEnter(object, EventArgs), DateTimeForm.button_MouseLeave(object, EventArgs), DateTimeForm.components, DateTimeForm.DateTimeForm() (+5 more)

### Community 352 - "Community 352"
Cohesion: 0.31
Nodes (13): DictionaryPropertyDescriptor<TKey, TValue>.CanResetValue(object), DictionaryPropertyDescriptor<TKey, TValue>.ComponentType, DictionaryPropertyDescriptor<TKey, TValue>.DictionaryPropertyDescriptor(IDictionary<TKey, TValue>, TKey, bool), DictionaryPropertyDescriptor<TKey, TValue>._dictionary, ServiceBusExplorer.UIHelpers.DictionaryPropertyDescriptor<TKey, TValue>, DictionaryPropertyDescriptor<TKey, TValue>.GetEditor(Type), DictionaryPropertyDescriptor<TKey, TValue>.GetValue(object), DictionaryPropertyDescriptor<TKey, TValue>.IsReadOnly (+5 more)

### Community 353 - "Community 353"
Cohesion: 0.19
Nodes (2): CollectionEditorForm, ServiceBusExplorer.Forms

### Community 354 - "Community 354"
Cohesion: 0.18
Nodes (2): SelectEntityForm, ServiceBusExplorer.Forms

### Community 355 - "Community 355"
Cohesion: 0.15
Nodes (9): AttributeList, ServiceBusExplorer.Helpers, CircularList, ServiceBusExplorer.Utilities.Helpers, List, MonitorRuleList, ServiceBusExplorer.UIHelpers, PropertyDescriptorList (+1 more)

### Community 356 - "Community 356"
Cohesion: 0.21
Nodes (3): EventGridArmTransport, LocalTokenCredential, ServiceBusExplorer.Tests.Helpers

### Community 357 - "Community 357"
Cohesion: 0.26
Nodes (2): ServiceBusExplorer.Helpers, ServiceBusNamespace

### Community 358 - "Community 358"
Cohesion: 0.28
Nodes (2): ServiceBusExplorer.ServiceBus.Helpers, ServiceBusPurger

### Community 359 - "Community 359"
Cohesion: 0.17
Nodes (3): IServiceBusEventHub, ServiceBusEventHub, ServiceBusExplorer.WindowsAzure

### Community 360 - "Community 360"
Cohesion: 0.18
Nodes (3): IServiceBusTopic, ServiceBusExplorer.WindowsAzure, ServiceBusTopic

### Community 363 - "Community 363"
Cohesion: 0.32
Nodes (3): NotificationHubRegistrationRequestTests, ServiceBusExplorer.Tests.Controls, TestView

### Community 364 - "Community 364"
Cohesion: 0.35
Nodes (11): EventHubClientCleanupTests.Consumer.Calls, EventHubClientCleanupTests.Producer.Calls, EventHubClientCleanupTests.Producer.Closed, ServiceBusExplorer.Tests.Helpers.EventHubClientCleanupTests.Consumer, EventHubClientCleanupTests.Producer.DisposeAsync(), EventHubClientCleanupTests.Consumer.DisposeAsync(), ServiceBusExplorer.Tests.Helpers.EventHubClientCleanupTests, EventHubClientCleanupTests.Producer.Fails (+3 more)

### Community 365 - "Community 365"
Cohesion: 0.45
Nodes (12): Program.FixtureConsumer.FixtureConsumer(), Phase3.EventHubsCheckpointFixture.Program.FixtureConsumer, Program.Group, Program.Hub, Program.Main(string[]), Program.Namespace, Program.Partition, Phase3.EventHubsCheckpointFixture.Program (+4 more)

### Community 366 - "Community 366"
Cohesion: 0.29
Nodes (12): VersionProvider.GetCurrentVersion(), VersionProvider.GetExeVersion(), VersionProvider.GetFormattedFileVersion(Assembly), VersionProvider.GetKnownReleaseVersion(IEnumerable<AssemblyMetadataAttribute>, WriteToLogDelegate), VersionProvider.GetKnownReleaseVersion(WriteToLogDelegate), VersionProviderTests.GetKnownReleaseVersion_UsesMetadataEmbeddedInTheCommonAssembly(), VersionProvider.GetServiceBusClientVersion(), VersionProvider.IsLatestVersion(Version, ReleaseInfo) (+4 more)

### Community 367 - "Community 367"
Cohesion: 0.26
Nodes (10): tools/, node:fs, node:path, content, files, findCsproj(), fs, path (+2 more)

### Community 368 - "Community 368"
Cohesion: 0.26
Nodes (2): ConnectFormEntraTests, ServiceBusExplorer.Tests.Forms

### Community 369 - "Community 369"
Cohesion: 0.21
Nodes (12): CreateEventGridSubscription(), CreateEventGridSubscriptionsNode(), CreateEventGridTopic(), createEventHubListenerMenuItem_Click(), createIoTHubListenerMenuItem_Click(), LoadEventGridSubscriptionsAsync(), publishEvent_Click(), receiveEvent_Click() (+4 more)

### Community 370 - "Community 370"
Cohesion: 0.23
Nodes (12): deleteEntity_Click(), exportEntity_Click(), FormatAbsolutePathForExport(), GetConsumerGroupList(), GetEventHubList(), GetNotificationHubList(), GetQueueList(), GetRelayList() (+4 more)

### Community 371 - "Community 371"
Cohesion: 0.18
Nodes (2): ReceiveModeForm, ServiceBusExplorer.Forms

### Community 372 - "Community 372"
Cohesion: 0.27
Nodes (2): ConfigurationHelper, ServiceBusExplorer.Common.Helpers

### Community 373 - "Community 373"
Cohesion: 0.24
Nodes (1): EventHubArmManagementTests

### Community 374 - "Community 374"
Cohesion: 0.29
Nodes (2): EventProcessorCheckpointHelper, ServiceBusExplorer.Helpers

### Community 375 - "Community 375"
Cohesion: 0.26
Nodes (12): CreateServiceBusClient(), GetDataPlaneConnectionString(), GetMessageSessionsFromModernDataPlane(), GetMessagesFromModernDataPlane(), GetMessagesFromModernSessionDataPlane(), GetModernReceiveWait(), GetServiceBusHelper2(), GetSessionStateFromModernDataPlane() (+4 more)

### Community 376 - "Community 376"
Cohesion: 0.20
Nodes (6): EntraCredentialCacheCollection, RecordingCredential, RecreatingOwnerForm, ServiceBusExplorer.Tests.Helpers, StubInteractiveCredential, InteractiveBrowserCredential

### Community 377 - "Community 377"
Cohesion: 0.26
Nodes (2): ServiceBusExplorer.Tests.Helpers, VersionProviderTests

### Community 378 - "Community 378"
Cohesion: 0.18
Nodes (3): IServiceBusConsumerGroup, ServiceBusConsumerGroup, ServiceBusExplorer.WindowsAzure

### Community 379 - "Community 379"
Cohesion: 0.17
Nodes (3): IServiceBusSubscription, ServiceBusExplorer.WindowsAzure, ServiceBusSubscription

### Community 380 - "Community 380"
Cohesion: 0.17
Nodes (2): IServiceBusEventHub, ServiceBusExplorer.WindowsAzure

### Community 381 - "Community 381"
Cohesion: 0.17
Nodes (2): IServiceBusQueue, ServiceBusExplorer.WindowsAzure

### Community 382 - "Community 382"
Cohesion: 0.22
Nodes (1): CheckBoxComboBoxItemList

### Community 383 - "Community 383"
Cohesion: 0.18
Nodes (2): HandleEventGridSubscriptionControl, ServiceBusExplorer.Controls

### Community 385 - "Community 385"
Cohesion: 0.40
Nodes (11): OptionForm.AddTenantIdIfMissing(string), OptionForm.btnDeleteTenantId_Click(object, EventArgs), EntraTenantIdItem.DisplayText, OptionForm.EntraTenantIdBindingList, ServiceBusExplorer.Common.Entities.EntraTenantIdItem, EntraTenantIdItem.Equals(object), EntraTenantIdItem.Equals(EntraTenantIdItem), EntraTenantIdItem.GetHashCode() (+3 more)

### Community 386 - "Community 386"
Cohesion: 0.38
Nodes (11): TimeFilterInfo.Adjust(string), TimeFilterInfo.TimeFilterInfo(), TimeFilterInfo.dateTime, TimeFilterInfo.OnChange, TimeFilterInfo.@operator, TimeFilterInfo.Operator, TimeFilterInfo.property, TimeFilterInfo.Property (+3 more)

### Community 387 - "Community 387"
Cohesion: 0.18
Nodes (11): FilterForm.AndPattern, FilterForm.MessageCountFilterOperator, FilterForm.MessageCountFilterValue, FilterForm.MessageCountPattern, FilterForm.operators, FilterForm.PathGroup, FilterForm.ReadFilterExpression(), FilterForm.StartWithPattern (+3 more)

### Community 388 - "Community 388"
Cohesion: 0.18
Nodes (11): FilterForm.bindingSource, FilterForm.CaptionFormat, FilterForm.FilterExpressionLabelFormat, FilterForm.InitializeControls(), FilterForm.lblFilterExpression, FilterForm.lblMessageCount, FilterForm.lblStartsWith, FilterForm.lblTimeFilters (+3 more)

### Community 389 - "Community 389"
Cohesion: 0.18
Nodes (11): HandleNotificationHubControl.BodyHeader, HandleNotificationHubControl.HeaderFormat, HandleNotificationHubControl.HeadersHeader, HandleNotificationHubControl.NotificationSentHeader, HandleNotificationHubControl.OutcomeFormat, HandleNotificationHubControl.ResultFormat, HandleNotificationHubControl.ResultsHeader, HandleNotificationHubControl.TagFormat (+3 more)

### Community 390 - "Community 390"
Cohesion: 0.22
Nodes (11): TestTopicControl.chart, TestTopicControl.grouperMessage, TestTopicControl.grouperReceiver, TestTopicControl.grouperReceiverStatistics, TestTopicControl.grouperSender, TestTopicControl.grouperSenderStatistics, TestTopicControl.receiverEnabledCheckBox_CheckedChanged(object, EventArgs), TestTopicControl.receiverEnabledCheckBox (+3 more)

### Community 391 - "Community 391"
Cohesion: 0.18
Nodes (8): EventGridNamespaceResource, EventGridNodeColorTests, ServiceBusExplorer.Tests.Forms, TestNamespace, TestSubscription, TestTopic, NamespaceTopicEventSubscriptionResource, NamespaceTopicResource

### Community 392 - "Community 392"
Cohesion: 0.35
Nodes (2): ServiceBusExplorer.Tests.Forms, SystemThemeTests

### Community 393 - "Community 393"
Cohesion: 0.18
Nodes (2): ServiceBusExplorer.Forms, TextForm

### Community 394 - "Community 394"
Cohesion: 0.24
Nodes (1): EventHubSendCancellationTests

### Community 395 - "Community 395"
Cohesion: 0.22
Nodes (3): Client, ServiceBusExplorer.Tests.Helpers, SessionInspectionTests

### Community 396 - "Community 396"
Cohesion: 0.27
Nodes (2): ServiceBusExplorer.Helpers, VersionProvider

### Community 397 - "Community 397"
Cohesion: 0.25
Nodes (4): ReplayEnvelopeStream, ServiceBusExplorer.Helpers, WcfReplayEnvelope, MemoryStream

### Community 398 - "Community 398"
Cohesion: 0.18
Nodes (3): IServiceBusRelay, ServiceBusExplorer.WindowsAzure, ServiceBusRelay

### Community 399 - "Community 399"
Cohesion: 0.31
Nodes (2): DesktopServiceBusConnection, ServiceBusExplorer.Helpers

### Community 400 - "Community 400"
Cohesion: 0.25
Nodes (2): MessageForm, ServiceBusExplorer.Forms

### Community 401 - "Community 401"
Cohesion: 0.18
Nodes (2): Phase3MessageFileTests, ServiceBusExplorer.Pilot.Tests

### Community 402 - "Community 402"
Cohesion: 0.18
Nodes (2): IServiceBusConsumerGroup, ServiceBusExplorer.WindowsAzure

### Community 403 - "Community 403"
Cohesion: 0.18
Nodes (2): IServiceBusSubscription, ServiceBusExplorer.WindowsAzure

### Community 404 - "Community 404"
Cohesion: 0.18
Nodes (2): IServiceBusTopic, ServiceBusExplorer.WindowsAzure

### Community 405 - "Community 405"
Cohesion: 0.22
Nodes (2): CheckBoxComboBox, PopupComboBox

### Community 406 - "Community 406"
Cohesion: 0.38
Nodes (10): PilotEditorAndConnectionTests.ClosingDuringDiscoveryWaitsForCancellationAndDisposesTheCandidate(), PilotEditorAndConnectionTests.CreateConnection(string), ServiceBusExplorer.Pilot.Tests.DesktopTestThread, PilotEditorAndConnectionTests.EditingBodyPreservesAnUnchangedDateTimeOffsetApplicationProperty(), PilotEditorAndConnectionTests.EditorAndCustomPropertyGridFillTheirGroupsAfterMovingBothSplitters(), PilotEditorAndConnectionTests.OpeningAnEditorDuringDiscoveryKeepsItsConnectionAliveAndDisposesTheCandidate(), ServiceBusExplorer.Pilot.Tests.PilotEditorAndConnectionTests, PilotEditorAndConnectionTests.RevertingTheEditorAfterASendAttemptRestoresTheDisplayedBody(bool) (+2 more)

### Community 407 - "Community 407"
Cohesion: 0.24
Nodes (10): ContainerForm.ContainerForm_FormClosing(object, FormClosingEventArgs), ContainerForm.ContainerForm_SizeChanged(object, EventArgs), ContainerForm.ControlMinHeight, ContainerForm.ControlMinWidth, ContainerForm.listenerClosePending, ContainerForm.listenerCloseReady, ContainerForm.logTraceListener, ContainerForm.mainSplitContainer_SplitterMoved(object, SplitterEventArgs) (+2 more)

### Community 408 - "Community 408"
Cohesion: 0.31
Nodes (10): ServiceBusEventHub.DeleteEventHub(string), ServiceBusEventHub.DeleteEventHub(EventHubDescription), ServiceBusEventHub.DeleteEventHubs(IEnumerable<string>), ServiceBusEventHub.EventHubCreated, ServiceBusEventHub.EventHubDeleted, ServiceBusEventHub.EventHubDescriptionCannotBeNull, ServiceBusEventHub.EventHubUpdated, ServiceBusEventHub.GetEventHubUri(string) (+2 more)

### Community 409 - "Community 409"
Cohesion: 0.24
Nodes (10): TestQueueControl.grouperMessage, TestQueueControl.grouperReceiver, TestQueueControl.grouperReceiverStatistics, TestQueueControl.grouperSenderStatistics, TestQueueControl.receiverEnabledCheckBox, TestQueueControl.receiverEnabledCheckBox_CheckedChanged(object, EventArgs), TestQueueControl.senderEnabledCheckBox, TestQueueControl.senderEnabledCheckBox_CheckedChanged(object, EventArgs) (+2 more)

### Community 410 - "Community 410"
Cohesion: 0.20
Nodes (7): EventArgs, PurgeOperationCompletedEventArgs, ServiceBusExplorer.ServiceBus.Helpers, PurgeOperationFailedEventArgs, ServiceBusExplorer.ServiceBus.Helpers, ServiceBusExplorer.Helpers, ServiceBusHelperEventArgs

### Community 411 - "Community 411"
Cohesion: 0.20
Nodes (5): EventHubConsumerClient, FailedConsumer, PartitionListenerFailureLogTests, ServiceBusExplorer.Tests.Helpers, MetadataClient

### Community 412 - "Community 412"
Cohesion: 0.20
Nodes (2): DeleteForm, ServiceBusExplorer.Forms

### Community 413 - "Community 413"
Cohesion: 0.42
Nodes (2): EventHubArmFormTests, ServiceBusExplorer.Tests.Forms

### Community 414 - "Community 414"
Cohesion: 0.22
Nodes (2): ParameterForm, ServiceBusExplorer.Forms

### Community 415 - "Community 415"
Cohesion: 0.22
Nodes (2): RegistrationForm, ServiceBusExplorer.Forms

### Community 416 - "Community 416"
Cohesion: 0.22
Nodes (2): RegistrationsForm, ServiceBusExplorer.Forms

### Community 417 - "Community 417"
Cohesion: 0.22
Nodes (2): ServiceBusExplorer.Forms, UploadCertificateForm

### Community 418 - "Community 418"
Cohesion: 0.20
Nodes (3): CustomDataContractBinarySerializer, ServiceBusExplorer.Helpers, XmlObjectSerializer

### Community 419 - "Community 419"
Cohesion: 0.40
Nodes (2): EventGridSubscriptionLoadsTests, ServiceBusExplorer.Tests.Helpers

### Community 420 - "Community 420"
Cohesion: 0.20
Nodes (1): RecordingEventHubs

### Community 421 - "Community 421"
Cohesion: 0.20
Nodes (2): JsonSerializerHelperTest, ServiceBusExplorer.Tests.Helpers

### Community 422 - "Community 422"
Cohesion: 0.20
Nodes (2): ListenerShutdownCoordinatorTests, ServiceBusExplorer.Tests.Helpers

### Community 423 - "Community 423"
Cohesion: 0.36
Nodes (1): ManagementEnumerationTests

### Community 424 - "Community 424"
Cohesion: 0.29
Nodes (2): MessageAndPropertiesHelper, ServiceBusExplorer.Helpers

### Community 425 - "Community 425"
Cohesion: 0.33
Nodes (2): ReceivedMessageReplayTests, ServiceBusExplorer.Tests.Helpers

### Community 426 - "Community 426"
Cohesion: 0.22
Nodes (3): Client, ServiceBusExplorer.Tests.Helpers, SessionBrowsingTests

### Community 427 - "Community 427"
Cohesion: 0.20
Nodes (3): IServiceBusNotificationHub, ServiceBusExplorer.WindowsAzure, ServiceBusNotificationHub

### Community 428 - "Community 428"
Cohesion: 0.38
Nodes (2): DesktopMessageFile, ServiceBusExplorer.Helpers

### Community 429 - "Community 429"
Cohesion: 0.20
Nodes (2): IServiceBusRelay, ServiceBusExplorer.WindowsAzure

### Community 433 - "Community 433"
Cohesion: 0.44
Nodes (9): EncodingType.ASCII, ServiceBusHelper.EncodingType, ServiceBusHelper.encodingType, ServiceBusExplorer.Enums.EncodingType, ServiceBusHelper.GetEncoding(), EncodingType.Unicode, EncodingType.UTF32, EncodingType.UTF7 (+1 more)

### Community 434 - "Community 434"
Cohesion: 0.44
Nodes (8): ServiceBusExplorerResources.BulkPurgeStrategy_ConfirmationMessage_All, ServiceBusExplorerResources.BulkPurgeStrategy_ConfirmationMessage_DeadletteredMessages, ServiceBusExplorerResources.BulkPurgeStrategy_ConfirmationMessage_Messages, ServiceBusExplorerResources.Culture, ServiceBusExplorerResources.resourceCulture, ServiceBusExplorerResources.resourceMan, ServiceBusExplorerResources.ResourceManager, ServiceBusExplorer.ServiceBusExplorerResources

### Community 435 - "Community 435"
Cohesion: 0.31
Nodes (9): ServiceBusExplorer.Controls.CalendarCell, DataGridViewDateTimePickerColumn.CellTemplate, DataGridViewDateTimePickerColumn.DataGridViewDateTimePickerColumn(), CalendarCell.CalendarCell(), ServiceBusExplorer.Controls.DataGridViewDateTimePickerColumn, CalendarCell.DefaultNewRowValue, CalendarCell.EditType, CalendarCell.InitializeEditingControl(int, object, DataGridViewCellStyle) (+1 more)

### Community 436 - "Community 436"
Cohesion: 0.44
Nodes (8): ManualWorkerThinkTimeTests.CancellationInterruptsThinkTimeAfterOneOperation(bool), ServiceBusExplorer.Tests.Helpers.ManualWorkerThinkTimeTests, ManualWorkerThinkTimeTests.Receiver.Reads, ManualWorkerThinkTimeTests.Receiver.ReceiveMessageAsync(TimeSpan?, CancellationToken), ServiceBusExplorer.Tests.Helpers.ManualWorkerThinkTimeTests.Receiver, ServiceBusExplorer.Tests.Helpers.ManualWorkerThinkTimeTests.Sender, ManualWorkerThinkTimeTests.Sender.SendMessageAsync(ServiceBusMessage, CancellationToken), ManualWorkerThinkTimeTests.Sender.Sends

### Community 437 - "Community 437"
Cohesion: 0.31
Nodes (8): ServiceBusPartition.ConsumerGroupCannotBeNull, ServiceBusPartition.ServiceBusPartition(ServiceBusNamespace, NamespaceManager), ServiceBusPartition.GetPartition(string, string, string), ServiceBusPartition.GetPartitions(string, string), ServiceBusPartition.GetPartitionUri(string, string, string), ServiceBusEntity.PathCannotBeNull, ServiceBusExplorer.WindowsAzure.ServiceBusPartition, ServiceBusPartition.servicePath

### Community 438 - "Community 438"
Cohesion: 0.39
Nodes (8): PartitionListenerControl.PartitionListenerControl(), ServiceBusExplorer.Tests.Helpers.PartitionListenerFailureLogTests.FailedConsumer, PartitionListenerFailureLogTests.Field(string), PartitionListenerFailureLogTests.Method(string), ServiceBusExplorer.Tests.Helpers.PartitionListenerFailureLogTests, PartitionListenerFailureLogTests.ReaderFailureIsVisibleBeforeLogStopsWhileUiContinuesPumping(), PartitionListenerFailureLogTests.FailedConsumer.ReadEventsFromPartitionAsync(string, EventPosition, ReadEventOptions, CancellationToken), PartitionListenerFailureLogTests.Set(object, string, object)

### Community 439 - "Community 439"
Cohesion: 0.47
Nodes (8): PartitionMetadataTests.MetadataClient.DisposeAsync(), PartitionMetadataTests.MetadataClient.Disposed, PartitionMetadataTests.FailedRequestWaitsForOtherRequestsBeforeDisposingClient(), PartitionMetadataTests.MetadataClient.GetPartitionPropertiesAsync(string, CancellationToken), ServiceBusExplorer.Tests.Helpers.PartitionMetadataTests.MetadataClient, ServiceBusExplorer.Tests.Helpers.PartitionMetadataTests, PartitionMetadataTests.MetadataClient.Requests, PartitionMetadataTests.StartsAllRequestsBeforeWaitingAndPublishesInPartitionOrder()

### Community 440 - "Community 440"
Cohesion: 0.36
Nodes (2): EventHubArmForm, ServiceBusExplorer.Forms

### Community 441 - "Community 441"
Cohesion: 0.22
Nodes (4): ConnectFormEntraTests, CountingPartition, ServiceBusExplorer.Tests.Forms, IServiceBusPartition

### Community 442 - "Community 442"
Cohesion: 0.22
Nodes (2): NewVersionAvailableForm, ServiceBusExplorer.Forms

### Community 443 - "Community 443"
Cohesion: 0.33
Nodes (2): ServiceBusExplorer.Tests.Helpers, SyntheticAdministrationClient

### Community 444 - "Community 444"
Cohesion: 0.33
Nodes (2): LogBrokeredMessageInspector, ServiceBusExplorer.Helpers

### Community 445 - "Community 445"
Cohesion: 0.33
Nodes (2): LogEventDataInspector, ServiceBusExplorer.Helpers

### Community 446 - "Community 446"
Cohesion: 0.22
Nodes (2): RetryHelperTests, ServiceBusExplorer.Tests.Helpers

### Community 447 - "Community 447"
Cohesion: 0.33
Nodes (8): EntityMessageCounts, QueueInfo, RuleInfo, ServiceBusEntityInfo, ServiceBusExplorer.Helpers, SubscriptionInfo, TopicInfo, IExtensibleDataObject

### Community 448 - "Community 448"
Cohesion: 0.33
Nodes (2): ServiceBusExplorer.ServiceBus.Helpers, ServiceBusHelper2

### Community 449 - "Community 449"
Cohesion: 0.22
Nodes (2): ServiceBusExplorer.Tests.Helpers, ServiceBusMessageAdapterTests

### Community 450 - "Community 450"
Cohesion: 0.22
Nodes (2): ServiceBusExplorer.Tests.Helpers, ServiceBusNamespaceEmulatorTests

### Community 451 - "Community 451"
Cohesion: 0.22
Nodes (4): ProbeGuard, ServiceBusExplorer.Tests.Helpers, ServiceBusProfileScopeTests, ServiceBusHelper2

### Community 452 - "Community 452"
Cohesion: 0.47
Nodes (2): ServiceBusExplorer.Helpers, TreeViewFilterHelper

### Community 453 - "Community 453"
Cohesion: 0.22
Nodes (9): Queue test receiver can create one messaging factory per receiver, Queue receiver inserts a configured delay between operations, Queue sender can allocate a messaging factory per sender, Queue sender inserts a configured delay between operations, Messaging factory, Queue test receiver, Queue test sender, Receiver think time (+1 more)

### Community 454 - "Community 454"
Cohesion: 0.42
Nodes (2): CustomColorHelper, ServiceBusExplorer.UIHelpers

### Community 455 - "Community 455"
Cohesion: 0.22
Nodes (2): IServiceBusNotificationHub, ServiceBusExplorer.WindowsAzure

### Community 456 - "Community 456"
Cohesion: 0.28
Nodes (2): ServiceBusEntity, ServiceBusExplorer.WindowsAzure

### Community 457 - "Community 457"
Cohesion: 0.25
Nodes (4): CheckBoxComboBoxListControl, CheckBoxProperties, ServiceBusExplorer.Controls, ScrollableControl

### Community 459 - "Community 459"
Cohesion: 0.39
Nodes (2): HeaderPanel, ServiceBusExplorer.Controls

### Community 460 - "Community 460"
Cohesion: 0.50
Nodes (8): NamespaceTopicEndpoint.Address, NamespaceTopicEndpoint.NamespaceTopicEndpoint(string), EventGridExplorerLibrary.NamespaceTopicEndpoint, EventGridLibraryTests.NamespaceTopicEndpoint_ConfiguredHostname_ProducesHttpsAddressAndTreeLabel(), EventGridLibraryTests.NamespaceTopicEndpoint_MissingHostname_ExplainsHowToRecover(string), EventGridLibraryTests.NamespaceTopicEndpoint_RejectsMalformedArmHostname(string), MainForm.PublishEventAsync(), NamespaceTopicEndpoint.ToString()

### Community 461 - "Community 461"
Cohesion: 0.50
Nodes (8): CustomMessageHeaderInfo.CustomMessageHeaderInfo(), CustomMessageHeaderInfo.CustomMessageHeaderInfo(string, string, string), CustomMessageHeaderInfo.CustomMessageHeaderInfo(), ServiceBusExplorer.Helpers.CustomMessageHeaderInfo, CustomMessageHeaderInfo.Headers, CustomMessageHeaderInfo.Name, CustomMessageHeaderInfo.Namespace, CustomMessageHeaderInfo.Value

### Community 462 - "Community 462"
Cohesion: 0.64
Nodes (8): CustomColorHelper.CreateColorFromRGB(int, int, int), ServiceBusExplorer.UIHelpers.CustomColorHelper, CustomStyleHelper.DrawAquaPill(Graphics, RectangleF, Color, Orientation), CustomColorHelper.OpacityMix(Color, Color, int), CustomColorHelper.OverlayMath(int, int), CustomColorHelper.OverlayMix(Color, Color, int), CustomColorHelper.SoftLightMath(int, int), CustomColorHelper.SoftLightMix(Color, Color, int)

### Community 463 - "Community 463"
Cohesion: 0.25
Nodes (2): ClipboardForm, ServiceBusExplorer.Forms

### Community 466 - "Community 466"
Cohesion: 0.32
Nodes (3): CustomMessageSessionAsyncHandler, ServiceBusExplorer.Helpers, IMessageSessionAsyncHandler

### Community 467 - "Community 467"
Cohesion: 0.29
Nodes (2): EventDataEnvelope, ServiceBusExplorer.Helpers

### Community 468 - "Community 468"
Cohesion: 0.32
Nodes (2): EventHubArmManagement, ServiceBusExplorer.Helpers

### Community 469 - "Community 469"
Cohesion: 0.39
Nodes (2): EventHubDiscoveryTests, ServiceBusExplorer.Tests.Helpers

### Community 470 - "Community 470"
Cohesion: 0.36
Nodes (3): ExpressionBuilder, ExpressionFilter, ServiceBusExplorer.Helpers

### Community 471 - "Community 471"
Cohesion: 0.25
Nodes (2): JsonSerializerHelper, ServiceBusExplorer.Utilities.Helpers

### Community 472 - "Community 472"
Cohesion: 0.29
Nodes (2): MainSettings, ServiceBusExplorer.Helpers

### Community 473 - "Community 473"
Cohesion: 0.25
Nodes (2): RetryHelper, ServiceBusExplorer.Helpers

### Community 474 - "Community 474"
Cohesion: 0.46
Nodes (2): ServiceBusExplorer.Helpers, ServiceBusManagementFilter

### Community 475 - "Community 475"
Cohesion: 0.29
Nodes (2): ServiceBusExplorer.Helpers, ServiceBusMessageAdapter

### Community 476 - "Community 476"
Cohesion: 0.32
Nodes (2): ServiceBusExplorer.NotificationHubs.Helpers, WindowsPhoneNotificationXmlBuilder

### Community 477 - "Community 477"
Cohesion: 0.32
Nodes (2): ServiceBusExplorer.Helpers, ZipBrokeredMessageInspector

### Community 478 - "Community 478"
Cohesion: 0.32
Nodes (2): ServiceBusExplorer.Helpers, ZipEventDataInspector

### Community 479 - "Community 479"
Cohesion: 0.25
Nodes (3): IPropertyValueUIService, PropertyValueUIService, ServiceBusExplorer.UIHelpers

### Community 480 - "Community 480"
Cohesion: 0.29
Nodes (3): IServiceBusRule, ServiceBusExplorer.WindowsAzure, ServiceBusRule

### Community 481 - "Community 481"
Cohesion: 0.39
Nodes (4): FixtureConsumer, Phase3.EventHubsCheckpointFixture, Program, VerifyReaderAsync()

### Community 482 - "Community 482"
Cohesion: 0.36
Nodes (2): MainForm, ServiceBusExplorer.Forms

### Community 483 - "Community 483"
Cohesion: 0.25
Nodes (5): ProfessionalColorTable, DarkColorTable, DarkToolStripRenderer, ServiceBusExplorer.UIHelpers.Theming, ToolStripProfessionalRenderer

### Community 484 - "Community 484"
Cohesion: 0.25
Nodes (3): EventGridSubscriptionLoads, ServiceBusExplorer.UIHelpers, TopicEntry

### Community 485 - "Community 485"
Cohesion: 0.29
Nodes (2): ListenerShutdownCoordinator, ServiceBusExplorer.UIHelpers

### Community 486 - "Community 486"
Cohesion: 0.29
Nodes (7): System.Configuration.DictionarySectionHandler, brokeredMessageGenerators configuration, brokeredMessageInspectors configuration, eventDataGenerators configuration, eventDataInspectors configuration, saltWaterFishes configuration, serviceBusNamespaces configuration

### Community 487 - "Community 487"
Cohesion: 0.29
Nodes (3): BindingList, ServiceBusExplorer.Helpers, SortableBindingList

### Community 488 - "Community 488"
Cohesion: 0.29
Nodes (2): EventGridExplorerLibrary, IEventGridControlPlaneClient

### Community 489 - "Community 489"
Cohesion: 0.33
Nodes (3): ComboBox, PopupComboBox, ServiceBusExplorer.Controls

### Community 490 - "Community 490"
Cohesion: 0.29
Nodes (3): NumericTextBox, ServiceBusExplorer.Controls, TextBox

### Community 492 - "Community 492"
Cohesion: 0.52
Nodes (7): CopyBodyButtonHelper.AddCopyBodyButton(Grouper, FastColoredTextBox), CopyBodyButtonHelper.ButtonHeight, CopyBodyButtonHelper.ButtonRightMargin, CopyBodyButtonHelper.ButtonTopMargin, CopyBodyButtonHelper.ButtonWidth, ServiceBusExplorer.UIHelpers.CopyBodyButtonHelper, CopyBodyButtonHelper.LayoutTextBoxWithCopyButton(Grouper, FastColoredTextBox, Button)

### Community 493 - "Community 493"
Cohesion: 0.33
Nodes (7): TestSubscriptionControl.btnCancel_Click(object, EventArgs), TestSubscriptionControl.CancelActions(), TestSubscriptionControl.cancelActionsTask, TestSubscriptionControl.closeRequested, TestSubscriptionControl.OnCancel, TestSubscriptionControl.PrepareStartAsync(), TestSubscriptionControl.ShutdownAsync()

### Community 494 - "Community 494"
Cohesion: 0.29
Nodes (7): PartitionListenerControl.CalculateLastColumnWidth(object), PartitionListenerControl.dataGridView_CellClick(object, DataGridViewCellEventArgs), PartitionListenerControl.dataGridView_Resize(object, EventArgs), PartitionListenerControl.dataGridView_RowsAdded(object, DataGridViewRowsAddedEventArgs), PartitionListenerControl.dataGridView_RowsRemoved(object, DataGridViewRowsRemovedEventArgs), PartitionListenerControl.dataGridView_Sorted(object, EventArgs), PartitionListenerControl.sorting

### Community 495 - "Community 495"
Cohesion: 0.67
Nodes (7): IdAttribute.CategoryId, CustomPropertyDescriptor.CategoryId, IdAttribute.IdAttribute(int, int), IdAttribute.IdAttribute(), ServiceBusExplorer.Helpers.IdAttribute, IdAttribute.PropertyId, CustomPropertyDescriptor.PropertyId

### Community 496 - "Community 496"
Cohesion: 0.29
Nodes (2): ListenerShutdownCoordinatorTests.CheckpointFileWriteFailureIsReportedToTheClosingCaller(), ServiceBusExplorer.Tests.Helpers.ListenerShutdownCoordinatorTests

### Community 497 - "Community 497"
Cohesion: 0.29
Nodes (7): ContainerForm.CloseLabel, ContainerForm.ContainerForm(ServiceBusHelper, MainForm, EventHubDescription, PartitionDescription), ContainerForm.HeaderTextTestEventHubFormat, ContainerForm.HeaderTextTestEventHubPartitionFormat, ContainerForm.SendEventsToEventHubFormat, ContainerForm.SendEventsToEventHubPartitionFormat, ContainerForm.testEventHubControl

### Community 498 - "Community 498"
Cohesion: 0.62
Nodes (7): MessageFormResubmissionTests.DuplicateDetectionProbe.DuplicateDetectionProbe(bool), MessageFormResubmissionTests.DestructiveReplayChecksTheActualDestinationUnlessGeneratingANewId(string, bool), MessageFormResubmissionTests.DuplicateDetectionProbe.duplicate, ServiceBusExplorer.Tests.Forms.MessageFormResubmissionTests.DuplicateDetectionProbe, MessageFormResubmissionTests.DuplicateDetectionProbe.GetQueueAsync(string, CancellationToken), MessageFormResubmissionTests.DuplicateDetectionProbe.GetTopicAsync(string, CancellationToken), MessageFormResubmissionTests.DuplicateDetectionProbe.Queried

### Community 499 - "Community 499"
Cohesion: 0.67
Nodes (7): ThemeNativeMethods.TabWindow.TabWindow(TabControl), ThemeNativeMethods.TabWindow.Dispose(), ThemeNativeMethods.TabWindow.HandleCreated(object, EventArgs), ThemeNativeMethods.TabWindow.HandleDestroyed(object, EventArgs), ThemeNativeMethods.TabWindow.tabs, ServiceBusExplorer.UIHelpers.Theming.ThemeNativeMethods.TabWindow, ThemeNativeMethods.TabWindow.WndProc(ref Message)

### Community 500 - "Community 500"
Cohesion: 0.38
Nodes (7): NativeMethods.MINMAXINFO.maxPosition, NativeMethods.MINMAXINFO.maxSize, NativeMethods.MINMAXINFO.maxTrackSize, ServiceBusExplorer.Controls.NativeMethods.MINMAXINFO, NativeMethods.MINMAXINFO.minTrackSize, Popup.OnGetMinMaxInfo(ref Message), NativeMethods.MINMAXINFO.reserved

### Community 501 - "Community 501"
Cohesion: 0.29
Nodes (4): EventHubProducerClient, Producer, Producer, ServiceBusExplorer.Tests.Helpers

### Community 502 - "Community 502"
Cohesion: 0.29
Nodes (5): Exception, LockDurationTooLowException, ServiceBusExplorer.Helpers, PartialMessageReadException, ServiceBusExplorer.Helpers

### Community 503 - "Community 503"
Cohesion: 0.29
Nodes (3): ConnectionSettingsPublicationCollection, ConnectionSettingsPublicationTests, ServiceBusExplorer.Tests.Forms

### Community 504 - "Community 504"
Cohesion: 0.29
Nodes (2): DateTimeForm, ServiceBusExplorer.Forms

### Community 505 - "Community 505"
Cohesion: 0.29
Nodes (2): DateTimeRangeForm, ServiceBusExplorer.Forms

### Community 506 - "Community 506"
Cohesion: 0.33
Nodes (2): ReceiveEventForm, ServiceBusExplorer.Forms

### Community 507 - "Community 507"
Cohesion: 0.29
Nodes (2): BrokeredMessageExtensions, ServiceBusExplorer.Helpers

### Community 508 - "Community 508"
Cohesion: 0.29
Nodes (2): ConversionHelperTests, ServiceBusExplorer.Tests.Helpers

### Community 509 - "Community 509"
Cohesion: 0.29
Nodes (2): EventDataEnvelopeTests, ServiceBusExplorer.Tests.Helpers

### Community 510 - "Community 510"
Cohesion: 0.43
Nodes (2): EventHubCheckpointBatchTests, ServiceBusExplorer.Tests.Helpers

### Community 511 - "Community 511"
Cohesion: 0.29
Nodes (3): Consumer, EventHubClientCleanupTests, ServiceBusExplorer.Tests.Helpers

### Community 512 - "Community 512"
Cohesion: 0.29
Nodes (5): Asset, GitHubReleaseProvider, Release, ReleaseInfo, ServiceBusExplorer.Utilities.Helpers

### Community 513 - "Community 513"
Cohesion: 0.38
Nodes (2): LegacyJwtCompatibilityTests, ServiceBusExplorer.Tests.Helpers

### Community 514 - "Community 514"
Cohesion: 0.29
Nodes (3): LogTraceListener, ServiceBusExplorer.Utilities.Helpers, TraceListener

### Community 515 - "Community 515"
Cohesion: 0.43
Nodes (2): MessageReplayBody, ServiceBusExplorer.Helpers

### Community 516 - "Community 516"
Cohesion: 0.29
Nodes (2): ModernSessionStateViewTests, ServiceBusExplorer.Tests.Helpers

### Community 517 - "Community 517"
Cohesion: 0.33
Nodes (2): NodeColorInfo, ServiceBusExplorer.Utilities.Helpers

### Community 518 - "Community 518"
Cohesion: 0.38
Nodes (2): ServiceBusExplorer.Helpers, SessionBrowser

### Community 519 - "Community 519"
Cohesion: 0.29
Nodes (3): ServiceBusExplorer.Helpers, SimpleSite, ISite

### Community 520 - "Community 520"
Cohesion: 0.29
Nodes (3): IServiceBusEntity, IServiceBusPartition, ServiceBusExplorer.WindowsAzure

### Community 521 - "Community 521"
Cohesion: 0.29
Nodes (2): ListenerControl, ServiceBusExplorer.Controls

### Community 522 - "Community 522"
Cohesion: 0.48
Nodes (2): MainForm, ServiceBusExplorer.Forms

### Community 523 - "Community 523"
Cohesion: 0.29
Nodes (3): ServiceBusEntity, ServiceBusExplorer.WindowsAzure, ServiceBusPartition

### Community 524 - "Community 524"
Cohesion: 0.29
Nodes (2): ServiceBusExplorer.Pilot.Tests, WcfReplayTests

### Community 525 - "Community 525"
Cohesion: 0.38
Nodes (2): Program, ServiceBusExplorer

### Community 526 - "Community 526"
Cohesion: 0.29
Nodes (2): FcmTemplateRegistrationTests, ServiceBusExplorer.Tests

### Community 527 - "Community 527"
Cohesion: 0.29
Nodes (2): ServiceBusExplorer.UIHelpers, WorkerOperationDrain

### Community 528 - "Community 528"
Cohesion: 0.29
Nodes (2): IServiceBusRule, ServiceBusExplorer.WindowsAzure

### Community 529 - "Community 529"
Cohesion: 0.47
Nodes (3): Designer TrayLargeIcon, src/ServiceBusExplorer/Controls/Windows/, Panel header and checkerboard glyph

### Community 530 - "Community 530"
Cohesion: 0.33
Nodes (3): ControlDesigner, CustomTrackBarDesigner, ServiceBusExplorer.Controls

### Community 534 - "Community 534"
Cohesion: 0.33
Nodes (2): NativeMethods, ServiceBusExplorer.Controls

### Community 535 - "Community 535"
Cohesion: 0.33
Nodes (2): NotificationHubRegistrationViewTests, ServiceBusExplorer.Tests.Controls

### Community 536 - "Community 536"
Cohesion: 0.40
Nodes (3): ReadOnlyPropertyGrid, ServiceBusExplorer.Controls, PropertyGrid

### Community 537 - "Community 537"
Cohesion: 0.67
Nodes (6): EventHubConnectionValidationTests.AcceptsCompatibleEndpoint(string), EventHubConnectionValidationTests.Compatible, ServiceBusExplorer.Helpers.EventHubConnectionValidation, ServiceBusExplorer.Tests.Helpers.EventHubConnectionValidationTests, EventHubConnectionValidationTests.RejectsIncompatibleInputsWithoutLeakingCredentials(string, string), EventHubConnectionValidation.ValidateIoTHubEndpoint(string, string)

### Community 538 - "Community 538"
Cohesion: 0.60
Nodes (6): EntityScopedSasPolicy.AuthorizationHeaders, EntityScopedSasPolicy.CreateClient(Uri, ServiceBusAdministrationClientOptions, Func<string>), EntityScopedSasPolicy.EntityScopedSasPolicy(Func<string>), ServiceBusExplorer.Helpers.EntityScopedSasPolicy, EntityScopedSasPolicy.getSignature, EntityScopedSasPolicy.OnSendingRequest(HttpMessage)

### Community 539 - "Community 539"
Cohesion: 0.33
Nodes (6): XmlSerializerHelper.Deserialize(string, Type), XmlSerializerHelper.Deserialize(Stream, Type), XmlSerializerHelper.Deserialize<T>(string), XmlSerializerHelper.Deserialize<T>(Stream), XmlSerializerHelper.Serialize(object), ServiceBusExplorer.Utilities.Helpers.XmlSerializerHelper

### Community 540 - "Community 540"
Cohesion: 0.53
Nodes (6): LanguageDetector.InternalSetFormattedMessage(string, FastColoredTextBox), ServiceBusExplorer.UIHelpers.LanguageDetector, LanguageDetector.SetFormattedMessage(ServiceBusHelper, EventDataMessage, FastColoredTextBox), LanguageDetector.SetFormattedMessage(ServiceBusHelper, string, FastColoredTextBox), LanguageDetector.SetFormattedMessage(string, FastColoredTextBox), LanguageDetector.SetFormattedMessage(ServiceBusHelper, BrokeredMessage, FastColoredTextBox)

### Community 541 - "Community 541"
Cohesion: 0.33
Nodes (3): EntraTenantIdItem, ServiceBusExplorer.Common.Entities, IEquatable

### Community 542 - "Community 542"
Cohesion: 0.33
Nodes (6): DashboardRefreshRowAsync(), DashboardRowSelected(), EnsureNodeHasBeenLazyLoaded(), LazyLoadNode(), SelectNodeInTree(), serviceBusTreeView_BeforeExpand()

### Community 543 - "Community 543"
Cohesion: 0.53
Nodes (6): testEntityInMDIMode_Click(), testEntityInSDIMode_Click(), TestQueue(), TestRelay(), TestSubscription(), TestTopic()

### Community 544 - "Community 544"
Cohesion: 0.40
Nodes (2): PublishEventForm, ServiceBusExplorer.Forms

### Community 545 - "Community 545"
Cohesion: 0.33
Nodes (4): ServiceBusExplorer.Tests.Forms, ThemeCountingPanel, IThemeAware, Panel

### Community 546 - "Community 546"
Cohesion: 0.40
Nodes (3): CancelScheduledMessagesHelper, OperationStatus, ServiceBusExplorer.ServiceBus.Helpers

### Community 547 - "Community 547"
Cohesion: 0.33
Nodes (3): CustomMessageSessionAsyncHandlerFactory, ServiceBusExplorer.Helpers, IMessageSessionAsyncHandlerFactory

### Community 548 - "Community 548"
Cohesion: 0.33
Nodes (3): EntityScopedSasPolicy, ServiceBusExplorer.Helpers, HttpPipelineSynchronousPolicy

### Community 549 - "Community 549"
Cohesion: 0.40
Nodes (2): EventDataExtensions, ServiceBusExplorer.Helpers

### Community 550 - "Community 550"
Cohesion: 0.33
Nodes (3): EventHubBatchRetryTests, FailingProducer, ServiceBusExplorer.Tests.Helpers

### Community 551 - "Community 551"
Cohesion: 0.53
Nodes (2): EventHubCheckpointBatch, ServiceBusExplorer.Helpers

### Community 552 - "Community 552"
Cohesion: 0.33
Nodes (2): EventHubCheckpointIdentityTests, ServiceBusExplorer.Tests.Helpers

### Community 553 - "Community 553"
Cohesion: 0.33
Nodes (3): InMemoryMessageDeferProvider, ServiceBusExplorer.Helpers, IMessageDeferProvider

### Community 554 - "Community 554"
Cohesion: 0.53
Nodes (2): MessageSerializationHelper, ServiceBusExplorer.Helpers

### Community 555 - "Community 555"
Cohesion: 0.47
Nodes (2): RegistrationTemplateEditor, ServiceBusExplorer.NotificationHubs.Helpers

### Community 556 - "Community 556"
Cohesion: 0.33
Nodes (2): ServiceBusBindingHelper, ServiceBusExplorer.Helpers

### Community 557 - "Community 557"
Cohesion: 0.40
Nodes (6): GetMessageAndProperties(), InspectReceivedMessages(), PublishConfirmedProgress(), ReceiveMessages(), ReceiveNextMessage(), SettleAndPublishReceive()

### Community 558 - "Community 558"
Cohesion: 0.40
Nodes (3): CaptureRequestPolicy, ServiceBusExplorer.Tests.Helpers, HttpPipelinePolicy

### Community 559 - "Community 559"
Cohesion: 0.33
Nodes (2): ServiceBusExplorer.Tests.Helpers, ServiceBusManagementFilterTests

### Community 560 - "Community 560"
Cohesion: 0.47
Nodes (1): PilotConnectionDiscoveryTests

### Community 561 - "Community 561"
Cohesion: 0.33
Nodes (2): SavedConnectionCompatibilityTests, ServiceBusExplorer.Pilot.Tests

### Community 562 - "Community 562"
Cohesion: 0.33
Nodes (2): NotificationHubConnectionStringTests, ServiceBusExplorer.Tests

### Community 563 - "Community 563"
Cohesion: 0.33
Nodes (2): ServiceBusExplorer.UIHelpers.Theming, ThemeSnapshot

### Community 564 - "Community 564"
Cohesion: 0.47
Nodes (2): CheckistBoxExtensions, ServiceBusExplorer.UIHelpers

### Community 565 - "Community 565"
Cohesion: 0.47
Nodes (2): CustomStyleHelper, ServiceBusExplorer.UIHelpers

### Community 566 - "Community 566"
Cohesion: 0.47
Nodes (2): ServiceBusExplorer.UIHelpers, SessionStateView

### Community 567 - "Community 567"
Cohesion: 0.40
Nodes (2): ServiceBusExplorer.UIHelpers, TestControlHelper

### Community 568 - "Community 568"
Cohesion: 0.40
Nodes (3): BodyWriter, ServiceBusExplorer.Helpers, StringBodyWriter

### Community 569 - "Community 569"
Cohesion: 0.40
Nodes (2): AccidentalDeletionPreventionCheckControl, ServiceBusExplorer.Controls

### Community 570 - "Community 570"
Cohesion: 0.40
Nodes (2): CheckBoxComboBox, ServiceBusExplorer.Controls

### Community 571 - "Community 571"
Cohesion: 0.40
Nodes (2): HandleEventGridNamespaceControl, ServiceBusExplorer.Controls

### Community 572 - "Community 572"
Cohesion: 0.40
Nodes (2): HandleEventGridSubscriptionControl, ServiceBusExplorer.Controls

### Community 573 - "Community 573"
Cohesion: 0.40
Nodes (2): HandleEventGridTopicControl, ServiceBusExplorer.Controls

### Community 575 - "Community 575"
Cohesion: 0.40
Nodes (2): HeaderPanel, ServiceBusExplorer.Controls

### Community 576 - "Community 576"
Cohesion: 0.40
Nodes (2): Popup, ServiceBusExplorer.Controls

### Community 577 - "Community 577"
Cohesion: 0.40
Nodes (2): PopupComboBox, ServiceBusExplorer.Controls

### Community 578 - "Community 578"
Cohesion: 0.40
Nodes (2): ServiceBusExplorer.Controls, StandardValueEditorUI

### Community 579 - "Community 579"
Cohesion: 0.40
Nodes (2): ServiceBusExplorer.Controls, TimeSpanControl

### Community 580 - "Community 580"
Cohesion: 0.70
Nodes (5): InMemoryMessageDeferProvider.Count, InMemoryMessageDeferProvider.Dequeue(out long), InMemoryMessageDeferProvider.Enqueue(long), ServiceBusExplorer.Helpers.InMemoryMessageDeferProvider, InMemoryMessageDeferProvider.queue

### Community 581 - "Community 581"
Cohesion: 0.40
Nodes (5): ThresholdDeviceMessage.DeviceId, ThresholdDeviceMessage.EventId, ServiceBusExplorer.Helpers.ThresholdDeviceMessage, ThresholdDeviceMessage.Timestamp, ThresholdDeviceMessage.Value

### Community 582 - "Community 582"
Cohesion: 0.40
Nodes (5): OnOffDeviceMessage.DeviceId, OnOffDeviceMessage.EventId, ServiceBusExplorer.Helpers.OnOffDeviceMessage, OnOffDeviceMessage.Timestamp, OnOffDeviceMessage.Value

### Community 583 - "Community 583"
Cohesion: 0.50
Nodes (5): TestQueueControl.DrawTabControlTabs(TabControl, DrawItemEventArgs, ImageList), TestQueueControl.mainTabControl, TestQueueControl.mainTabControl_DrawItem(object, DrawItemEventArgs), TestQueueControl.messageTabControl_DrawItem(object, DrawItemEventArgs), TestQueueControl.messageTabControl

### Community 584 - "Community 584"
Cohesion: 0.50
Nodes (5): TestTopicControl.DrawTabControlTabs(TabControl, DrawItemEventArgs, ImageList), TestTopicControl.mainTabControl, TestTopicControl.mainTabControl_DrawItem(object, DrawItemEventArgs), TestTopicControl.messageTabControl, TestTopicControl.messageTabControl_DrawItem(object, DrawItemEventArgs)

### Community 585 - "Community 585"
Cohesion: 0.70
Nodes (5): WcfReplayEnvelope.GetReplayEnvelopeEncoder(BinaryData), WcfReplayEnvelope.MaxHeaderSize, WcfReplayEnvelope.Retarget(ServiceBusMessage, Func<Uri>), ServiceBusHelper.RetargetTrackedEnvelope(ServiceBusMessage, string), ServiceBusExplorer.Helpers.WcfReplayEnvelope

### Community 586 - "Community 586"
Cohesion: 0.60
Nodes (4): ServiceBusExplorer.Tests.Helpers.LegacyJwtCompatibilityTests, LegacyJwtCompatibilityTests.LegacyServiceBusTokenProviderParsesSyntheticCallbackToken(), LegacyJwtCompatibilityTests.RelayTokenProviderParsesSyntheticCallbackToken(), LegacyJwtCompatibilityTests.SyntheticToken(string)

### Community 587 - "Community 587"
Cohesion: 0.40
Nodes (3): DataGridViewButtonCell, DataGridViewDeleteButtonCell, ServiceBusExplorer.UIHelpers

### Community 588 - "Community 588"
Cohesion: 0.40
Nodes (3): Form, ServiceBusExplorer.Forms, ThemedForm

### Community 589 - "Community 589"
Cohesion: 0.40
Nodes (2): AboutForm, ServiceBusExplorer.Forms

### Community 590 - "Community 590"
Cohesion: 0.40
Nodes (2): ChangeQueueStatusForm, ServiceBusExplorer.Forms

### Community 591 - "Community 591"
Cohesion: 0.40
Nodes (2): ChangeStatusForm, ServiceBusExplorer.Forms

### Community 592 - "Community 592"
Cohesion: 0.40
Nodes (2): ClipboardForm, ServiceBusExplorer.Forms

### Community 593 - "Community 593"
Cohesion: 0.40
Nodes (2): CollectionEditorForm, ServiceBusExplorer.Forms

### Community 594 - "Community 594"
Cohesion: 0.40
Nodes (2): ConnectForm, ServiceBusExplorer.Forms

### Community 595 - "Community 595"
Cohesion: 0.40
Nodes (2): ContainerForm, ServiceBusExplorer.Forms

### Community 596 - "Community 596"
Cohesion: 0.40
Nodes (2): CreateEventGridSubscriptionForm, ServiceBusExplorer.Forms

### Community 597 - "Community 597"
Cohesion: 0.40
Nodes (2): CreateEventGridTopicForm, ServiceBusExplorer.Forms

### Community 598 - "Community 598"
Cohesion: 0.40
Nodes (2): DateTimeForm, ServiceBusExplorer.Forms

### Community 599 - "Community 599"
Cohesion: 0.40
Nodes (2): DateTimeRangeForm, ServiceBusExplorer.Forms

### Community 600 - "Community 600"
Cohesion: 0.40
Nodes (2): DeleteForm, ServiceBusExplorer.Forms

### Community 601 - "Community 601"
Cohesion: 0.50
Nodes (2): EntraWindowOwners, ServiceBusExplorer.Forms

### Community 602 - "Community 602"
Cohesion: 0.40
Nodes (2): EventDataForm, ServiceBusExplorer.Forms

### Community 603 - "Community 603"
Cohesion: 0.40
Nodes (2): EventHubPartitionNodeTests, ServiceBusExplorer.Tests.Forms

### Community 604 - "Community 604"
Cohesion: 0.40
Nodes (2): FilterForm, ServiceBusExplorer.Forms

### Community 605 - "Community 605"
Cohesion: 0.40
Nodes (2): MainForm, ServiceBusExplorer.Forms

### Community 606 - "Community 606"
Cohesion: 0.40
Nodes (2): MessageForm, ServiceBusExplorer.Forms

### Community 607 - "Community 607"
Cohesion: 0.40
Nodes (2): NewVersionAvailableForm, ServiceBusExplorer.Forms

### Community 608 - "Community 608"
Cohesion: 0.40
Nodes (2): OptionForm, ServiceBusExplorer.Forms

### Community 609 - "Community 609"
Cohesion: 0.40
Nodes (2): ParameterForm, ServiceBusExplorer.Forms

### Community 610 - "Community 610"
Cohesion: 0.40
Nodes (2): PublishEventForm, ServiceBusExplorer.Forms

### Community 611 - "Community 611"
Cohesion: 0.40
Nodes (2): ReceiveEventForm, ServiceBusExplorer.Forms

### Community 612 - "Community 612"
Cohesion: 0.40
Nodes (2): ReceiveModeForm, ServiceBusExplorer.Forms

### Community 613 - "Community 613"
Cohesion: 0.40
Nodes (2): RegistrationForm, ServiceBusExplorer.Forms

### Community 614 - "Community 614"
Cohesion: 0.40
Nodes (2): RegistrationsForm, ServiceBusExplorer.Forms

### Community 615 - "Community 615"
Cohesion: 0.40
Nodes (2): SelectEntityForm, ServiceBusExplorer.Forms

### Community 616 - "Community 616"
Cohesion: 0.40
Nodes (2): ServiceBusExplorer.Forms, TextForm

### Community 617 - "Community 617"
Cohesion: 0.40
Nodes (2): ServiceBusExplorer.Forms, UploadCertificateForm

### Community 618 - "Community 618"
Cohesion: 0.40
Nodes (2): ConnectionPreparationTests, ServiceBusExplorer.Tests.Helpers

### Community 619 - "Community 619"
Cohesion: 0.40
Nodes (3): CustomTypeDescriptionProvider, ServiceBusExplorer.Helpers, TypeDescriptionProvider

### Community 620 - "Community 620"
Cohesion: 0.50
Nodes (2): RecordingCredential, ServiceBusExplorer.Tests.Helpers

### Community 621 - "Community 621"
Cohesion: 0.40
Nodes (2): EventHubCheckpointIdentity, ServiceBusExplorer.Helpers

### Community 622 - "Community 622"
Cohesion: 0.40
Nodes (2): EventHubConnectionValidationTests, ServiceBusExplorer.Tests.Helpers

### Community 623 - "Community 623"
Cohesion: 0.40
Nodes (2): EventProcessorCheckpointInfo, ServiceBusExplorer.Helpers

### Community 624 - "Community 624"
Cohesion: 0.40
Nodes (2): IBrokeredMessageInspector, ServiceBusExplorer.Helpers

### Community 625 - "Community 625"
Cohesion: 0.40
Nodes (2): IEventDataInspector, ServiceBusExplorer.Helpers

### Community 626 - "Community 626"
Cohesion: 0.40
Nodes (2): IMessageDeferProvider, ServiceBusExplorer.Helpers

### Community 627 - "Community 627"
Cohesion: 0.40
Nodes (2): LegacyManagementConnectionSettingsTests, ServiceBusExplorer.Tests.Helpers

### Community 628 - "Community 628"
Cohesion: 0.40
Nodes (2): MainSettingsEntraTenantIdsTests, ServiceBusExplorer.Tests.Helpers

### Community 629 - "Community 629"
Cohesion: 0.40
Nodes (2): PartitionMetadataTests, ServiceBusExplorer.Tests.Helpers

### Community 630 - "Community 630"
Cohesion: 0.40
Nodes (4): ReadOnlyList, ServiceBusExplorer.Utilities.Helpers, ICollection, IList

### Community 631 - "Community 631"
Cohesion: 0.50
Nodes (2): ServiceBusExplorer.Utilities.Helpers, XmlHelper

### Community 632 - "Community 632"
Cohesion: 0.40
Nodes (2): ServiceBusExplorer.Utilities.Helpers, XmlSerializerHelper

### Community 633 - "Community 633"
Cohesion: 0.50
Nodes (2): DesktopEventHubReader, ServiceBusExplorer.Helpers

### Community 634 - "Community 634"
Cohesion: 0.40
Nodes (2): DesktopMessage, ServiceBusExplorer.Helpers

### Community 635 - "Community 635"
Cohesion: 0.40
Nodes (1): DesktopConfigurationTests

### Community 636 - "Community 636"
Cohesion: 0.40
Nodes (2): PilotDesktopCollection, PilotEntraPreferencesTests

### Community 637 - "Community 637"
Cohesion: 0.50
Nodes (2): AssemblyVersionShould, ServiceBusExplorer.Tests

### Community 638 - "Community 638"
Cohesion: 0.50
Nodes (2): ServiceBusExplorer.UIHelpers.Theming, ThemeManager

### Community 639 - "Community 639"
Cohesion: 0.50
Nodes (2): ColorContrast, ServiceBusExplorer.UIHelpers

### Community 640 - "Community 640"
Cohesion: 0.40
Nodes (2): ControlHelper, ServiceBusExplorer.UIHelpers

### Community 641 - "Community 641"
Cohesion: 0.40
Nodes (2): CopyBodyButtonHelper, ServiceBusExplorer.UIHelpers

### Community 642 - "Community 642"
Cohesion: 0.40
Nodes (2): DataGridViewHelper, ServiceBusExplorer.UIHelpers

### Community 643 - "Community 643"
Cohesion: 0.40
Nodes (2): EventHubClientCleanup, ServiceBusExplorer.UIHelpers

### Community 644 - "Community 644"
Cohesion: 0.50
Nodes (2): LanguageDetector, ServiceBusExplorer.UIHelpers

### Community 645 - "Community 645"
Cohesion: 0.40
Nodes (2): NativeMethods, ServiceBusExplorer.UIHelpers

### Community 646 - "Community 646"
Cohesion: 0.50
Nodes (2): NotificationHubSettingsRecovery, ServiceBusExplorer.UIHelpers

### Community 647 - "Community 647"
Cohesion: 0.40
Nodes (3): RegistrationPageRequests, Request, ServiceBusExplorer.UIHelpers

### Community 648 - "Community 648"
Cohesion: 0.40
Nodes (3): ScrollBarHelper, ServiceBusExplorer.UIHelpers, Win32

### Community 649 - "Community 649"
Cohesion: 0.50
Nodes (2): ServiceBusExplorer.UIHelpers, WaitCursorScope

### Community 650 - "Community 650"
Cohesion: 0.40
Nodes (2): HeaderPanel, KIS.Controls.Windows

### Community 651 - "Community 651"
Cohesion: 0.67
Nodes (2): FastColoredTextBox 2.16.23.0, src/ServiceBusExplorer/Libraries/

### Community 652 - "Community 652"
Cohesion: 0.50
Nodes (3): ArgumentException, FcmServiceAccountImportException, ServiceBusExplorer.Controls

### Community 653 - "Community 653"
Cohesion: 0.50
Nodes (2): CheckBox, CheckBoxComboBoxItem

### Community 654 - "Community 654"
Cohesion: 0.50
Nodes (2): HandleConsumerGroupControl, ServiceBusExplorer.Controls

### Community 655 - "Community 655"
Cohesion: 0.50
Nodes (2): HandleEventHubControl, ServiceBusExplorer.Controls

### Community 656 - "Community 656"
Cohesion: 0.50
Nodes (2): HandleNotificationHubControl, ServiceBusExplorer.Controls

### Community 659 - "Community 659"
Cohesion: 0.50
Nodes (2): HandlePartitionControl, ServiceBusExplorer.Controls

### Community 660 - "Community 660"
Cohesion: 0.50
Nodes (2): HandleQueueControl, ServiceBusExplorer.Controls

### Community 662 - "Community 662"
Cohesion: 0.50
Nodes (2): HandleRelayControl, ServiceBusExplorer.Controls

### Community 663 - "Community 663"
Cohesion: 0.50
Nodes (2): HandleRuleControl, ServiceBusExplorer.Controls

### Community 664 - "Community 664"
Cohesion: 0.50
Nodes (2): HandleSubscriptionControl, ServiceBusExplorer.Controls

### Community 666 - "Community 666"
Cohesion: 0.50
Nodes (2): HandleTopicControl, ServiceBusExplorer.Controls

### Community 667 - "Community 667"
Cohesion: 0.50
Nodes (2): ListenerControl, ServiceBusExplorer.Controls

### Community 668 - "Community 668"
Cohesion: 0.50
Nodes (2): PartitionListenerControl, ServiceBusExplorer.Controls

### Community 671 - "Community 671"
Cohesion: 0.50
Nodes (2): ServiceBusExplorer.Controls, TestEventHubControl

### Community 672 - "Community 672"
Cohesion: 0.50
Nodes (2): ServiceBusExplorer.Controls, TestQueueControl

### Community 673 - "Community 673"
Cohesion: 0.50
Nodes (2): ServiceBusExplorer.Controls, TestRelayControl

### Community 674 - "Community 674"
Cohesion: 0.50
Nodes (2): ServiceBusExplorer.Controls, TestSubscriptionControl

### Community 675 - "Community 675"
Cohesion: 0.50
Nodes (2): ServiceBusExplorer.Controls, TestTopicControl

### Community 678 - "Community 678"
Cohesion: 0.67
Nodes (4): TestTopicControl.brokeredMessageGeneratorPropertyGrid, TestTopicControl.cboBrokeredMessageGeneratorType, TestTopicControl.cboBrokeredMessageGeneratorType_SelectedIndexChanged(object, EventArgs), TestTopicControl.grouperBrokeredMessageGenerator_CustomPaint(PaintEventArgs)

### Community 679 - "Community 679"
Cohesion: 0.67
Nodes (4): TestQueueControl.brokeredMessageGeneratorPropertyGrid, TestQueueControl.cboBrokeredMessageGeneratorType, TestQueueControl.cboBrokeredMessageGeneratorType_SelectedIndexChanged(object, EventArgs), TestQueueControl.grouperBrokeredMessageGenerator_CustomPaint(PaintEventArgs)

### Community 680 - "Community 680"
Cohesion: 0.83
Nodes (4): StringBodyWriter.content, StringBodyWriter.StringBodyWriter(string), StringBodyWriter.OnWriteBodyContents(XmlDictionaryWriter), ServiceBusExplorer.Helpers.StringBodyWriter

### Community 681 - "Community 681"
Cohesion: 0.67
Nodes (4): TabControlHelper.DrawTabControlTabs(TabControl, DrawItemEventArgs, ImageList), TabControlHelper.DrawTitles(TabControl, DrawItemEventArgs), ServiceBusExplorer.UIHelpers.TabControlHelper, OptionForm.tabControlOptions_DrawItem(object, DrawItemEventArgs)

### Community 682 - "Community 682"
Cohesion: 0.50
Nodes (4): NotificationHubRegistrationViewTests.EmptyServerPageProjectsNoRowsWithOrWithoutFilter(), NotificationHubRegistrationViewTests.FilterUsesAllLoadedServerPagesWithoutShowingNonmatchingRows(), ServiceBusExplorer.Tests.Controls.NotificationHubRegistrationViewTests, NotificationHubRegistrationViewTests.RefreshedPagesFollowServerOrderAndClearingFilterShowsCurrentPage()

### Community 683 - "Community 683"
Cohesion: 0.50
Nodes (2): EventGridExplorerLibrary, NamespaceTopicEndpoint

### Community 684 - "Community 684"
Cohesion: 0.50
Nodes (2): EventGridConnectForm, ServiceBusExplorer.Forms

### Community 685 - "Community 685"
Cohesion: 0.50
Nodes (2): AdministrationApiVersionTests, ServiceBusExplorer.Tests.Helpers

### Community 686 - "Community 686"
Cohesion: 0.50
Nodes (2): ConnectionStringHelper, Microsoft.Azure.ServiceBusExplorer.Helpers

### Community 687 - "Community 687"
Cohesion: 0.50
Nodes (2): ConversionHelper, ServiceBusExplorer.Utilities.Helpers

### Community 688 - "Community 688"
Cohesion: 0.50
Nodes (2): EventHubConnectionValidation, ServiceBusExplorer.Helpers

### Community 689 - "Community 689"
Cohesion: 0.50
Nodes (2): GenericCopier, ServiceBusExplorer.Helpers

### Community 690 - "Community 690"
Cohesion: 0.50
Nodes (2): IBrokeredMessageGenerator, ServiceBusExplorer.Helpers

### Community 691 - "Community 691"
Cohesion: 0.50
Nodes (2): IEnumerableExtensions, Microsoft.Azure.ServiceBusExplorer.Helpers

### Community 692 - "Community 692"
Cohesion: 0.50
Nodes (2): IEventDataGenerator, ServiceBusExplorer.Helpers

### Community 693 - "Community 693"
Cohesion: 0.50
Nodes (2): LegacyManagementConnectionSettings, ServiceBusExplorer.Helpers

### Community 694 - "Community 694"
Cohesion: 0.50
Nodes (3): NotificationInfo, ServiceBusExplorer.NotificationHubs.Helpers, TagInfo

### Community 695 - "Community 695"
Cohesion: 0.50
Nodes (2): PathHelper, ServiceBusExplorer.Utilities.Helpers

### Community 696 - "Community 696"
Cohesion: 0.50
Nodes (2): QueueDescriptionExtensions, ServiceBusExplorer.Helpers

### Community 697 - "Community 697"
Cohesion: 0.50
Nodes (2): ServiceBusExplorer.Utilities.Helpers, StringExtensions

### Community 698 - "Community 698"
Cohesion: 0.50
Nodes (2): ServiceBusExplorer.Utilities.Helpers, TimeFilterInfo

### Community 699 - "Community 699"
Cohesion: 0.50
Nodes (2): ServiceBusExplorer.Helpers, TimeSpanExtensions

### Community 700 - "Community 700"
Cohesion: 0.50
Nodes (2): ServiceBusExplorer.Helpers, TopicDescriptionExtensions

### Community 701 - "Community 701"
Cohesion: 0.50
Nodes (2): ServiceBusExplorer.Utilities.Helpers, XmlLinqExtensions

### Community 702 - "Community 702"
Cohesion: 0.67
Nodes (4): Send a relay test request with an XML calculator body, Relay test client combines XML request with custom message headers, Relay test client, XML message body

### Community 703 - "Community 703"
Cohesion: 0.50
Nodes (2): EventGridExplorerLibrary, NamespaceTopic

### Community 704 - "Community 704"
Cohesion: 0.67
Nodes (1): Program

### Community 705 - "Community 705"
Cohesion: 0.50
Nodes (2): CommandLineOptions, ServiceBusExplorer

### Community 706 - "Community 706"
Cohesion: 0.50
Nodes (2): FileVersionShould, ServiceBusExplorer.Tests

### Community 707 - "Community 707"
Cohesion: 0.50
Nodes (2): IThemeAware, ServiceBusExplorer.UIHelpers.Theming

### Community 708 - "Community 708"
Cohesion: 0.50
Nodes (2): ProviderInstaller, ServiceBusExplorer.UIHelpers

### Community 718 - "Community 718"
Cohesion: 0.67
Nodes (3): MessageFormat.Json, ServiceBusExplorer.Helpers.MessageFormat, MessageFormat.Xml

### Community 719 - "Community 719"
Cohesion: 1.00
Nodes (3): ServiceBusExplorer.Utilities.Helpers.StringExtensions, StringExtensions.ToMemoryStream(string, Encoding), StringExtensions.ToMemoryStream(string)

### Community 720 - "Community 720"
Cohesion: 0.67
Nodes (1): AddIns

### Community 721 - "Community 721"
Cohesion: 0.67
Nodes (2): AuthorizationRuleWrapper, ServiceBusExplorer.Helpers

### Community 722 - "Community 722"
Cohesion: 0.67
Nodes (2): BrokeredMessageTemplate, ServiceBusExplorer.Helpers

### Community 723 - "Community 723"
Cohesion: 0.67
Nodes (2): ConfigurationFileCollection, ServiceBusExplorer.Tests.Helpers

### Community 724 - "Community 724"
Cohesion: 0.67
Nodes (2): ConfigurationParameters, ServiceBusExplorer.Helpers

### Community 725 - "Community 725"
Cohesion: 0.67
Nodes (2): Constants, ServiceBusExplorer.Helpers

### Community 726 - "Community 726"
Cohesion: 0.67
Nodes (2): CustomMessageHeaderInfo, ServiceBusExplorer.Helpers

### Community 727 - "Community 727"
Cohesion: 0.67
Nodes (2): CustomMessageSessionAsyncHandlerConfiguration, ServiceBusExplorer.Helpers

### Community 728 - "Community 728"
Cohesion: 0.67
Nodes (2): EventDataTemplate, ServiceBusExplorer.Helpers

### Community 729 - "Community 729"
Cohesion: 0.67
Nodes (2): EventGridSubscriptionWrapper, ServiceBusExplorer.Helpers

### Community 730 - "Community 730"
Cohesion: 0.67
Nodes (2): FilterExpressionHelper, ServiceBusExplorer.Helpers

### Community 731 - "Community 731"
Cohesion: 0.67
Nodes (2): IResourceAttribute, ServiceBusExplorer.Helpers

### Community 732 - "Community 732"
Cohesion: 0.67
Nodes (2): MessagePropertyInfo, ServiceBusExplorer.Helpers

### Community 733 - "Community 733"
Cohesion: 0.67
Nodes (2): NotificationHubAuthorizationRuleWrapper, ServiceBusExplorer.NotificationHubs.Helpers

### Community 734 - "Community 734"
Cohesion: 0.67
Nodes (2): RelayWrapper, ServiceBusExplorer.Relay.Helpers

### Community 735 - "Community 735"
Cohesion: 0.67
Nodes (2): RuleWrapper, ServiceBusExplorer.Helpers

### Community 736 - "Community 736"
Cohesion: 0.67
Nodes (3): CreateDataPlaneTransactionScope(), ExecuteManualReceive(), ExecuteReceiveTransaction()

### Community 737 - "Community 737"
Cohesion: 0.67
Nodes (2): ServiceBusExplorer.Helpers, SessionInfo

### Community 738 - "Community 738"
Cohesion: 0.67
Nodes (2): ServiceBusExplorer.Helpers, SubscriptionWrapper

### Community 739 - "Community 739"
Cohesion: 0.67
Nodes (2): ServiceBusExplorer.Helpers, UrlSegmentWrapper

### Community 740 - "Community 740"
Cohesion: 0.67
Nodes (2): ServiceBusExplorer.Helpers, UserPropertyWrapper

### Community 741 - "Community 741"
Cohesion: 0.67
Nodes (1): AddIns

### Community 742 - "Community 742"
Cohesion: 0.67
Nodes (2): PartitionCheckpoint, ServiceBusExplorer.Helpers

### Community 743 - "Community 743"
Cohesion: 0.67
Nodes (2): Resources, ServiceBusExplorer.Properties

### Community 744 - "Community 744"
Cohesion: 0.67
Nodes (2): ServiceBusExplorer.Properties, Settings

### Community 747 - "Community 747"
Cohesion: 0.67
Nodes (1): DesktopTestThread

### Community 748 - "Community 748"
Cohesion: 0.67
Nodes (2): ServiceBusExplorer, ServiceBusExplorerResources

### Community 749 - "Community 749"
Cohesion: 0.67
Nodes (2): ServiceBusExplorer.UIHelpers.Theming, ThemePalette

### Community 750 - "Community 750"
Cohesion: 0.67
Nodes (2): MonitorRule, ServiceBusExplorer.UIHelpers

### Community 751 - "Community 751"
Cohesion: 0.67
Nodes (2): IServiceBusEntity, ServiceBusExplorer.WindowsAzure

### Community 752 - "Community 752"
Cohesion: 1.00
Nodes (2): Microsoft.ServiceBus.Configuration.BasicHttpRelayBindingCollectionElement, basicHttpRelayBinding WCF extension

### Community 753 - "Community 753"
Cohesion: 1.00
Nodes (2): Microsoft.ServiceBus.Configuration.ConnectionStatusElement, connectionStatusBehavior WCF extension

### Community 754 - "Community 754"
Cohesion: 1.00
Nodes (2): Microsoft.ServiceBus.Configuration.HttpRelayTransportElement, httpRelayTransport WCF extension

### Community 755 - "Community 755"
Cohesion: 1.00
Nodes (2): Microsoft.ServiceBus.Configuration.HttpsRelayTransportElement, httpsRelayTransport WCF extension

### Community 756 - "Community 756"
Cohesion: 1.00
Nodes (2): Microsoft.ServiceBus.Configuration.NetEventRelayBindingCollectionElement, netEventRelayBinding WCF extension

### Community 757 - "Community 757"
Cohesion: 1.00
Nodes (2): Microsoft.ServiceBus.Configuration.NetOnewayRelayBindingCollectionElement, netOnewayRelayBinding WCF extension

### Community 758 - "Community 758"
Cohesion: 1.00
Nodes (2): Microsoft.ServiceBus.Configuration.NetTcpRelayBindingCollectionElement, netTcpRelayBinding WCF extension

### Community 759 - "Community 759"
Cohesion: 1.00
Nodes (2): Microsoft.ServiceBus.Configuration.RelayedOnewayTransportElement, onewayRelayTransport WCF extension

### Community 760 - "Community 760"
Cohesion: 1.00
Nodes (2): Microsoft.ServiceBus.Configuration.ServiceRegistrySettingsElement, serviceRegistrySettings WCF extension

### Community 761 - "Community 761"
Cohesion: 1.00
Nodes (2): Microsoft.ServiceBus.Configuration.TcpRelayTransportElement, tcpRelayTransport WCF extension

### Community 762 - "Community 762"
Cohesion: 1.00
Nodes (2): Microsoft.ServiceBus.Configuration.TransportClientEndpointBehaviorElement, transportClientEndpointBehavior WCF extension

### Community 763 - "Community 763"
Cohesion: 1.00
Nodes (2): Microsoft.ServiceBus.Configuration.WebHttpRelayBindingCollectionElement, webHttpRelayBinding WCF extension

### Community 764 - "Community 764"
Cohesion: 1.00
Nodes (2): Microsoft.ServiceBus.Configuration.WS2007HttpRelayBindingCollectionElement, ws2007HttpRelayBinding WCF extension

### Community 765 - "Community 765"
Cohesion: 1.00
Nodes (2): Microsoft.ServiceBus.Messaging.Configuration.NetMessagingBindingCollectionElement, netMessagingBinding WCF extension

### Community 766 - "Community 766"
Cohesion: 1.00
Nodes (2): Microsoft.ServiceBus.Messaging.Configuration.NetMessagingTransportExtensionElement, netMessagingTransport WCF extension

### Community 767 - "Community 767"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer.Controls

### Community 768 - "Community 768"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer.Controls

### Community 769 - "Community 769"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer.Controls

### Community 771 - "Community 771"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer.Controls

### Community 773 - "Community 773"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer.Enums

### Community 774 - "Community 774"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer.Enums

### Community 775 - "Community 775"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer.Enums

### Community 776 - "Community 776"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer.Enums

### Community 777 - "Community 777"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer.Enums

### Community 778 - "Community 778"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer.Enums

### Community 780 - "Community 780"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer.Forms

### Community 781 - "Community 781"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer

### Community 782 - "Community 782"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer.Utilities.Helpers

### Community 783 - "Community 783"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer.Utilities.Helpers

### Community 784 - "Community 784"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer.ServiceBus.Helpers

### Community 785 - "Community 785"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer.Helpers

### Community 803 - "Community 803"
Cohesion: 1.00
Nodes (1): Common.csproj

### Community 804 - "Community 804"
Cohesion: 1.00
Nodes (1): Common.Pilot.csproj

### Community 805 - "Community 805"
Cohesion: 1.00
Nodes (1): EventGridExplorerLibrary.csproj

### Community 806 - "Community 806"
Cohesion: 1.00
Nodes (1): EventHubs.csproj

### Community 807 - "Community 807"
Cohesion: 1.00
Nodes (1): NotificationHubs.csproj

### Community 808 - "Community 808"
Cohesion: 1.00
Nodes (1): NotificationHubs.Pilot.csproj

### Community 809 - "Community 809"
Cohesion: 1.00
Nodes (1): Relay.csproj

### Community 810 - "Community 810"
Cohesion: 1.00
Nodes (1): ServiceBus.csproj

### Community 811 - "Community 811"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer.csproj

### Community 812 - "Community 812"
Cohesion: 1.00
Nodes (1): ServiceBusExplorer.Pilot.csproj

### Community 813 - "Community 813"
Cohesion: 1.00
Nodes (1): Utilities.csproj

## Knowledge Gaps
- **1535 isolated node(s):** `ServiceBusExplorer.Abstractions`, `Azure.ResourceManager.EventHubs`, `EventGridExplorerLibrary.csproj`, `EventHubs.csproj`, `Relay.csproj` (+1530 more)
  These have ≤1 connection - possible missing edges or undocumented components.
- **Thin community `Entra Sign-In Integration Tests`** (1 nodes): `ServiceBusExplorer`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Release and Compatibility Scripts`** (1 nodes): `TestQueueControl`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Gradient Group Box Controls`** (1 nodes): `HandleQueueControl`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Entity Selection Dialog`** (1 nodes): `HandleNotificationHubControl`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Main Window Navigation State`** (2 nodes): `ServiceBusExplorer.NotificationHubs.Helpers`, `WindowsNotificationXmlBuilder`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `FastColoredTextBox API Reference`** (1 nodes): `HandleSubscriptionControl`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Notification Hub Access Policies`** (1 nodes): `OptionForm`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Desktop Pilot Compatibility Tests`** (1 nodes): `ServiceBusHelperEntraTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Event Hub Partition Details`** (1 nodes): `TestEventHubControl`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Destructive Read Result Retention`** (2 nodes): `ConnectForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Partition Event Inspection`** (2 nodes): `ServiceBusExplorer.Helpers`, `TwoFilesConfiguration`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Topic Load Test Parameters`** (1 nodes): `PartitionListenerControl`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Dropdown Checkbox Appearance`** (1 nodes): `TestTopicControl`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Consumer Group and Relay Management`** (2 nodes): `HandleEventHubControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `ReSharper Solution Preferences`** (2 nodes): `HandleTopicControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Event Grid Client Test Doubles`** (2 nodes): `DebugVersionInformation_IsVisibleButCannotOpenAnUpgradePrompt()`, `ThemeReviewTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Listener Information Refresh`** (2 nodes): `HandleRelayControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Administration Import Contract Tests`** (2 nodes): `ServiceBusExplorer.Helpers`, `ServiceBusManagementClient`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Threshold Telemetry Event Generation`** (1 nodes): `ServiceBusManagementClientTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Event Grid Subscription Filters`** (1 nodes): `TestRelayControl`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Namespace Entity URI Construction`** (1 nodes): `TestSubscriptionControl`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Batched Partition Checkpoints`** (2 nodes): `HandleConsumerGroupControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Operation Retry Policies`** (2 nodes): `ConnectFormEntraTests`, `ServiceBusExplorer.Tests.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Shared Access Policy Rights`** (2 nodes): `ServiceBusExplorer.Tests.Helpers`, `TwoFilesConfigurationTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Gradient Panel Headers`** (2 nodes): `ImportExportHelper`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Event Grid Topic Properties`** (2 nodes): `MainForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Entity Status Dialog`** (1 nodes): `FakeAdministrationClient`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Dynamic Property Descriptors`** (2 nodes): `ServiceBusExplorer.Helpers`, `ServiceBusManagementMapper`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Listener Message Inspection`** (2 nodes): `FilterForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Upstream Release Version Tests`** (2 nodes): `ServiceBusExplorer.Tests.Forms`, `ThemeRegressionTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Subscription Test Timeouts`** (1 nodes): `SessionListenerLifecycleTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Calendar Cell Editing`** (2 nodes): `ServiceBusExplorer.UIHelpers.Theming`, `ThemeManager`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Notification Delivery Logging`** (2 nodes): `EventGridExplorerLibrary`, `EventGridFilterFactory`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Event Batch Retry Tests`** (2 nodes): `ServiceBusExplorer.Tests.Helpers`, `ServiceBusNamespaceEntraTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Partition Listener Logging Tests`** (2 nodes): `MainSettingsThemeTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Event Grid Publish Endpoint`** (2 nodes): `ServiceBusExplorer.Tests.Helpers`, `ServiceBusHelperTest`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Color Mixing and Opacity`** (2 nodes): `NotificationHubReviewRegressionTests`, `ServiceBusExplorer.Tests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Native Tab Window Theming`** (2 nodes): `ServiceBusExplorer.UIHelpers.Theming`, `ThemeManager`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Popup Size Constraints`** (2 nodes): `HandleRuleControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Pilot Add-in Compatibility Probe`** (1 nodes): `ServiceBusDataPlaneCompatibilityTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Legacy JWT Compatibility Tests`** (1 nodes): `SessionReadinessTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Vendored Text Editor`** (2 nodes): `HandlePartitionControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `HTTPS Relay Transport`** (2 nodes): `ServiceBusExplorer.Tests.Helpers`, `ServiceBusManagementMapperTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Event Relay Binding`** (1 nodes): `ServiceBusManagementClientTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `One-Way Relay Binding`** (2 nodes): `MainForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `WCF Messaging Transport`** (2 nodes): `EventDataForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 312`** (2 nodes): `OptionFormThemeTests`, `ServiceBusExplorer.Tests.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 316`** (1 nodes): `LegacyManagementIsolationTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 327`** (1 nodes): `MessageFormResubmissionTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 330`** (2 nodes): `ServiceBusExplorer.Tests.Helpers`, `UpstreamReleaseVersionTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 331`** (2 nodes): `ServiceBusExplorer.UIHelpers.Theming`, `ThemeManager`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 332`** (2 nodes): `HeaderPanel`, `KIS.Controls.Windows`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 339`** (2 nodes): `ContainerForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 340`** (2 nodes): `CreateEventGridSubscriptionForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 341`** (2 nodes): `ServiceBusExplorer.Tests.Helpers`, `TreeViewFilterHelperTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 347`** (2 nodes): `NotificationHubEditorReloadTests`, `ServiceBusExplorer.Tests.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 353`** (2 nodes): `CollectionEditorForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 354`** (2 nodes): `SelectEntityForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 357`** (2 nodes): `ServiceBusExplorer.Helpers`, `ServiceBusNamespace`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 358`** (2 nodes): `ServiceBusExplorer.ServiceBus.Helpers`, `ServiceBusPurger`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 368`** (2 nodes): `ConnectFormEntraTests`, `ServiceBusExplorer.Tests.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 371`** (2 nodes): `ReceiveModeForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 372`** (2 nodes): `ConfigurationHelper`, `ServiceBusExplorer.Common.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 373`** (1 nodes): `EventHubArmManagementTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 374`** (2 nodes): `EventProcessorCheckpointHelper`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 377`** (2 nodes): `ServiceBusExplorer.Tests.Helpers`, `VersionProviderTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 380`** (2 nodes): `IServiceBusEventHub`, `ServiceBusExplorer.WindowsAzure`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 381`** (2 nodes): `IServiceBusQueue`, `ServiceBusExplorer.WindowsAzure`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 382`** (1 nodes): `CheckBoxComboBoxItemList`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 383`** (2 nodes): `HandleEventGridSubscriptionControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 392`** (2 nodes): `ServiceBusExplorer.Tests.Forms`, `SystemThemeTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 393`** (2 nodes): `ServiceBusExplorer.Forms`, `TextForm`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 394`** (1 nodes): `EventHubSendCancellationTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 396`** (2 nodes): `ServiceBusExplorer.Helpers`, `VersionProvider`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 399`** (2 nodes): `DesktopServiceBusConnection`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 400`** (2 nodes): `MessageForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 401`** (2 nodes): `Phase3MessageFileTests`, `ServiceBusExplorer.Pilot.Tests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 402`** (2 nodes): `IServiceBusConsumerGroup`, `ServiceBusExplorer.WindowsAzure`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 403`** (2 nodes): `IServiceBusSubscription`, `ServiceBusExplorer.WindowsAzure`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 404`** (2 nodes): `IServiceBusTopic`, `ServiceBusExplorer.WindowsAzure`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 405`** (2 nodes): `CheckBoxComboBox`, `PopupComboBox`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 412`** (2 nodes): `DeleteForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 413`** (2 nodes): `EventHubArmFormTests`, `ServiceBusExplorer.Tests.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 414`** (2 nodes): `ParameterForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 415`** (2 nodes): `RegistrationForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 416`** (2 nodes): `RegistrationsForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 417`** (2 nodes): `ServiceBusExplorer.Forms`, `UploadCertificateForm`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 419`** (2 nodes): `EventGridSubscriptionLoadsTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 420`** (1 nodes): `RecordingEventHubs`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 421`** (2 nodes): `JsonSerializerHelperTest`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 422`** (2 nodes): `ListenerShutdownCoordinatorTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 423`** (1 nodes): `ManagementEnumerationTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 424`** (2 nodes): `MessageAndPropertiesHelper`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 425`** (2 nodes): `ReceivedMessageReplayTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 428`** (2 nodes): `DesktopMessageFile`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 429`** (2 nodes): `IServiceBusRelay`, `ServiceBusExplorer.WindowsAzure`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 440`** (2 nodes): `EventHubArmForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 442`** (2 nodes): `NewVersionAvailableForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 443`** (2 nodes): `ServiceBusExplorer.Tests.Helpers`, `SyntheticAdministrationClient`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 444`** (2 nodes): `LogBrokeredMessageInspector`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 445`** (2 nodes): `LogEventDataInspector`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 446`** (2 nodes): `RetryHelperTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 448`** (2 nodes): `ServiceBusExplorer.ServiceBus.Helpers`, `ServiceBusHelper2`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 449`** (2 nodes): `ServiceBusExplorer.Tests.Helpers`, `ServiceBusMessageAdapterTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 450`** (2 nodes): `ServiceBusExplorer.Tests.Helpers`, `ServiceBusNamespaceEmulatorTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 452`** (2 nodes): `ServiceBusExplorer.Helpers`, `TreeViewFilterHelper`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 454`** (2 nodes): `CustomColorHelper`, `ServiceBusExplorer.UIHelpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 455`** (2 nodes): `IServiceBusNotificationHub`, `ServiceBusExplorer.WindowsAzure`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 456`** (2 nodes): `ServiceBusEntity`, `ServiceBusExplorer.WindowsAzure`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 459`** (2 nodes): `HeaderPanel`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 463`** (2 nodes): `ClipboardForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 467`** (2 nodes): `EventDataEnvelope`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 468`** (2 nodes): `EventHubArmManagement`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 469`** (2 nodes): `EventHubDiscoveryTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 471`** (2 nodes): `JsonSerializerHelper`, `ServiceBusExplorer.Utilities.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 472`** (2 nodes): `MainSettings`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 473`** (2 nodes): `RetryHelper`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 474`** (2 nodes): `ServiceBusExplorer.Helpers`, `ServiceBusManagementFilter`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 475`** (2 nodes): `ServiceBusExplorer.Helpers`, `ServiceBusMessageAdapter`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 476`** (2 nodes): `ServiceBusExplorer.NotificationHubs.Helpers`, `WindowsPhoneNotificationXmlBuilder`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 477`** (2 nodes): `ServiceBusExplorer.Helpers`, `ZipBrokeredMessageInspector`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 478`** (2 nodes): `ServiceBusExplorer.Helpers`, `ZipEventDataInspector`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 482`** (2 nodes): `MainForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 485`** (2 nodes): `ListenerShutdownCoordinator`, `ServiceBusExplorer.UIHelpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 488`** (2 nodes): `EventGridExplorerLibrary`, `IEventGridControlPlaneClient`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 496`** (2 nodes): `ListenerShutdownCoordinatorTests.CheckpointFileWriteFailureIsReportedToTheClosingCaller()`, `ServiceBusExplorer.Tests.Helpers.ListenerShutdownCoordinatorTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 504`** (2 nodes): `DateTimeForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 505`** (2 nodes): `DateTimeRangeForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 506`** (2 nodes): `ReceiveEventForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 507`** (2 nodes): `BrokeredMessageExtensions`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 508`** (2 nodes): `ConversionHelperTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 509`** (2 nodes): `EventDataEnvelopeTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 510`** (2 nodes): `EventHubCheckpointBatchTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 513`** (2 nodes): `LegacyJwtCompatibilityTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 515`** (2 nodes): `MessageReplayBody`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 516`** (2 nodes): `ModernSessionStateViewTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 517`** (2 nodes): `NodeColorInfo`, `ServiceBusExplorer.Utilities.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 518`** (2 nodes): `ServiceBusExplorer.Helpers`, `SessionBrowser`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 521`** (2 nodes): `ListenerControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 522`** (2 nodes): `MainForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 524`** (2 nodes): `ServiceBusExplorer.Pilot.Tests`, `WcfReplayTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 525`** (2 nodes): `Program`, `ServiceBusExplorer`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 526`** (2 nodes): `FcmTemplateRegistrationTests`, `ServiceBusExplorer.Tests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 527`** (2 nodes): `ServiceBusExplorer.UIHelpers`, `WorkerOperationDrain`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 528`** (2 nodes): `IServiceBusRule`, `ServiceBusExplorer.WindowsAzure`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 534`** (2 nodes): `NativeMethods`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 535`** (2 nodes): `NotificationHubRegistrationViewTests`, `ServiceBusExplorer.Tests.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 544`** (2 nodes): `PublishEventForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 549`** (2 nodes): `EventDataExtensions`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 551`** (2 nodes): `EventHubCheckpointBatch`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 552`** (2 nodes): `EventHubCheckpointIdentityTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 554`** (2 nodes): `MessageSerializationHelper`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 555`** (2 nodes): `RegistrationTemplateEditor`, `ServiceBusExplorer.NotificationHubs.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 556`** (2 nodes): `ServiceBusBindingHelper`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 559`** (2 nodes): `ServiceBusExplorer.Tests.Helpers`, `ServiceBusManagementFilterTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 560`** (1 nodes): `PilotConnectionDiscoveryTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 561`** (2 nodes): `SavedConnectionCompatibilityTests`, `ServiceBusExplorer.Pilot.Tests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 562`** (2 nodes): `NotificationHubConnectionStringTests`, `ServiceBusExplorer.Tests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 563`** (2 nodes): `ServiceBusExplorer.UIHelpers.Theming`, `ThemeSnapshot`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 564`** (2 nodes): `CheckistBoxExtensions`, `ServiceBusExplorer.UIHelpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 565`** (2 nodes): `CustomStyleHelper`, `ServiceBusExplorer.UIHelpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 566`** (2 nodes): `ServiceBusExplorer.UIHelpers`, `SessionStateView`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 567`** (2 nodes): `ServiceBusExplorer.UIHelpers`, `TestControlHelper`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 569`** (2 nodes): `AccidentalDeletionPreventionCheckControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 570`** (2 nodes): `CheckBoxComboBox`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 571`** (2 nodes): `HandleEventGridNamespaceControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 572`** (2 nodes): `HandleEventGridSubscriptionControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 573`** (2 nodes): `HandleEventGridTopicControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 575`** (2 nodes): `HeaderPanel`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 576`** (2 nodes): `Popup`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 577`** (2 nodes): `PopupComboBox`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 578`** (2 nodes): `ServiceBusExplorer.Controls`, `StandardValueEditorUI`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 579`** (2 nodes): `ServiceBusExplorer.Controls`, `TimeSpanControl`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 589`** (2 nodes): `AboutForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 590`** (2 nodes): `ChangeQueueStatusForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 591`** (2 nodes): `ChangeStatusForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 592`** (2 nodes): `ClipboardForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 593`** (2 nodes): `CollectionEditorForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 594`** (2 nodes): `ConnectForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 595`** (2 nodes): `ContainerForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 596`** (2 nodes): `CreateEventGridSubscriptionForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 597`** (2 nodes): `CreateEventGridTopicForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 598`** (2 nodes): `DateTimeForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 599`** (2 nodes): `DateTimeRangeForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 600`** (2 nodes): `DeleteForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 601`** (2 nodes): `EntraWindowOwners`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 602`** (2 nodes): `EventDataForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 603`** (2 nodes): `EventHubPartitionNodeTests`, `ServiceBusExplorer.Tests.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 604`** (2 nodes): `FilterForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 605`** (2 nodes): `MainForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 606`** (2 nodes): `MessageForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 607`** (2 nodes): `NewVersionAvailableForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 608`** (2 nodes): `OptionForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 609`** (2 nodes): `ParameterForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 610`** (2 nodes): `PublishEventForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 611`** (2 nodes): `ReceiveEventForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 612`** (2 nodes): `ReceiveModeForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 613`** (2 nodes): `RegistrationForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 614`** (2 nodes): `RegistrationsForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 615`** (2 nodes): `SelectEntityForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 616`** (2 nodes): `ServiceBusExplorer.Forms`, `TextForm`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 617`** (2 nodes): `ServiceBusExplorer.Forms`, `UploadCertificateForm`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 618`** (2 nodes): `ConnectionPreparationTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 620`** (2 nodes): `RecordingCredential`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 621`** (2 nodes): `EventHubCheckpointIdentity`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 622`** (2 nodes): `EventHubConnectionValidationTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 623`** (2 nodes): `EventProcessorCheckpointInfo`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 624`** (2 nodes): `IBrokeredMessageInspector`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 625`** (2 nodes): `IEventDataInspector`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 626`** (2 nodes): `IMessageDeferProvider`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 627`** (2 nodes): `LegacyManagementConnectionSettingsTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 628`** (2 nodes): `MainSettingsEntraTenantIdsTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 629`** (2 nodes): `PartitionMetadataTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 631`** (2 nodes): `ServiceBusExplorer.Utilities.Helpers`, `XmlHelper`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 632`** (2 nodes): `ServiceBusExplorer.Utilities.Helpers`, `XmlSerializerHelper`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 633`** (2 nodes): `DesktopEventHubReader`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 634`** (2 nodes): `DesktopMessage`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 635`** (1 nodes): `DesktopConfigurationTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 636`** (2 nodes): `PilotDesktopCollection`, `PilotEntraPreferencesTests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 637`** (2 nodes): `AssemblyVersionShould`, `ServiceBusExplorer.Tests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 638`** (2 nodes): `ServiceBusExplorer.UIHelpers.Theming`, `ThemeManager`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 639`** (2 nodes): `ColorContrast`, `ServiceBusExplorer.UIHelpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 640`** (2 nodes): `ControlHelper`, `ServiceBusExplorer.UIHelpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 641`** (2 nodes): `CopyBodyButtonHelper`, `ServiceBusExplorer.UIHelpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 642`** (2 nodes): `DataGridViewHelper`, `ServiceBusExplorer.UIHelpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 643`** (2 nodes): `EventHubClientCleanup`, `ServiceBusExplorer.UIHelpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 644`** (2 nodes): `LanguageDetector`, `ServiceBusExplorer.UIHelpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 645`** (2 nodes): `NativeMethods`, `ServiceBusExplorer.UIHelpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 646`** (2 nodes): `NotificationHubSettingsRecovery`, `ServiceBusExplorer.UIHelpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 649`** (2 nodes): `ServiceBusExplorer.UIHelpers`, `WaitCursorScope`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 650`** (2 nodes): `HeaderPanel`, `KIS.Controls.Windows`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 651`** (2 nodes): `FastColoredTextBox 2.16.23.0`, `src/ServiceBusExplorer/Libraries/`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 653`** (2 nodes): `CheckBox`, `CheckBoxComboBoxItem`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 654`** (2 nodes): `HandleConsumerGroupControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 655`** (2 nodes): `HandleEventHubControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 656`** (2 nodes): `HandleNotificationHubControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 659`** (2 nodes): `HandlePartitionControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 660`** (2 nodes): `HandleQueueControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 662`** (2 nodes): `HandleRelayControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 663`** (2 nodes): `HandleRuleControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 664`** (2 nodes): `HandleSubscriptionControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 666`** (2 nodes): `HandleTopicControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 667`** (2 nodes): `ListenerControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 668`** (2 nodes): `PartitionListenerControl`, `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 671`** (2 nodes): `ServiceBusExplorer.Controls`, `TestEventHubControl`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 672`** (2 nodes): `ServiceBusExplorer.Controls`, `TestQueueControl`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 673`** (2 nodes): `ServiceBusExplorer.Controls`, `TestRelayControl`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 674`** (2 nodes): `ServiceBusExplorer.Controls`, `TestSubscriptionControl`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 675`** (2 nodes): `ServiceBusExplorer.Controls`, `TestTopicControl`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 683`** (2 nodes): `EventGridExplorerLibrary`, `NamespaceTopicEndpoint`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 684`** (2 nodes): `EventGridConnectForm`, `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 685`** (2 nodes): `AdministrationApiVersionTests`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 686`** (2 nodes): `ConnectionStringHelper`, `Microsoft.Azure.ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 687`** (2 nodes): `ConversionHelper`, `ServiceBusExplorer.Utilities.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 688`** (2 nodes): `EventHubConnectionValidation`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 689`** (2 nodes): `GenericCopier`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 690`** (2 nodes): `IBrokeredMessageGenerator`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 691`** (2 nodes): `IEnumerableExtensions`, `Microsoft.Azure.ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 692`** (2 nodes): `IEventDataGenerator`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 693`** (2 nodes): `LegacyManagementConnectionSettings`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 695`** (2 nodes): `PathHelper`, `ServiceBusExplorer.Utilities.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 696`** (2 nodes): `QueueDescriptionExtensions`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 697`** (2 nodes): `ServiceBusExplorer.Utilities.Helpers`, `StringExtensions`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 698`** (2 nodes): `ServiceBusExplorer.Utilities.Helpers`, `TimeFilterInfo`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 699`** (2 nodes): `ServiceBusExplorer.Helpers`, `TimeSpanExtensions`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 700`** (2 nodes): `ServiceBusExplorer.Helpers`, `TopicDescriptionExtensions`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 701`** (2 nodes): `ServiceBusExplorer.Utilities.Helpers`, `XmlLinqExtensions`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 703`** (2 nodes): `EventGridExplorerLibrary`, `NamespaceTopic`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 704`** (1 nodes): `Program`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 705`** (2 nodes): `CommandLineOptions`, `ServiceBusExplorer`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 706`** (2 nodes): `FileVersionShould`, `ServiceBusExplorer.Tests`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 707`** (2 nodes): `IThemeAware`, `ServiceBusExplorer.UIHelpers.Theming`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 708`** (2 nodes): `ProviderInstaller`, `ServiceBusExplorer.UIHelpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 720`** (1 nodes): `AddIns`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 721`** (2 nodes): `AuthorizationRuleWrapper`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 722`** (2 nodes): `BrokeredMessageTemplate`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 723`** (2 nodes): `ConfigurationFileCollection`, `ServiceBusExplorer.Tests.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 724`** (2 nodes): `ConfigurationParameters`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 725`** (2 nodes): `Constants`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 726`** (2 nodes): `CustomMessageHeaderInfo`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 727`** (2 nodes): `CustomMessageSessionAsyncHandlerConfiguration`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 728`** (2 nodes): `EventDataTemplate`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 729`** (2 nodes): `EventGridSubscriptionWrapper`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 730`** (2 nodes): `FilterExpressionHelper`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 731`** (2 nodes): `IResourceAttribute`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 732`** (2 nodes): `MessagePropertyInfo`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 733`** (2 nodes): `NotificationHubAuthorizationRuleWrapper`, `ServiceBusExplorer.NotificationHubs.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 734`** (2 nodes): `RelayWrapper`, `ServiceBusExplorer.Relay.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 735`** (2 nodes): `RuleWrapper`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 737`** (2 nodes): `ServiceBusExplorer.Helpers`, `SessionInfo`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 738`** (2 nodes): `ServiceBusExplorer.Helpers`, `SubscriptionWrapper`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 739`** (2 nodes): `ServiceBusExplorer.Helpers`, `UrlSegmentWrapper`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 740`** (2 nodes): `ServiceBusExplorer.Helpers`, `UserPropertyWrapper`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 741`** (1 nodes): `AddIns`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 742`** (2 nodes): `PartitionCheckpoint`, `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 743`** (2 nodes): `Resources`, `ServiceBusExplorer.Properties`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 744`** (2 nodes): `ServiceBusExplorer.Properties`, `Settings`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 747`** (1 nodes): `DesktopTestThread`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 748`** (2 nodes): `ServiceBusExplorer`, `ServiceBusExplorerResources`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 749`** (2 nodes): `ServiceBusExplorer.UIHelpers.Theming`, `ThemePalette`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 750`** (2 nodes): `MonitorRule`, `ServiceBusExplorer.UIHelpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 751`** (2 nodes): `IServiceBusEntity`, `ServiceBusExplorer.WindowsAzure`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 752`** (2 nodes): `Microsoft.ServiceBus.Configuration.BasicHttpRelayBindingCollectionElement`, `basicHttpRelayBinding WCF extension`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 753`** (2 nodes): `Microsoft.ServiceBus.Configuration.ConnectionStatusElement`, `connectionStatusBehavior WCF extension`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 754`** (2 nodes): `Microsoft.ServiceBus.Configuration.HttpRelayTransportElement`, `httpRelayTransport WCF extension`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 755`** (2 nodes): `Microsoft.ServiceBus.Configuration.HttpsRelayTransportElement`, `httpsRelayTransport WCF extension`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 756`** (2 nodes): `Microsoft.ServiceBus.Configuration.NetEventRelayBindingCollectionElement`, `netEventRelayBinding WCF extension`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 757`** (2 nodes): `Microsoft.ServiceBus.Configuration.NetOnewayRelayBindingCollectionElement`, `netOnewayRelayBinding WCF extension`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 758`** (2 nodes): `Microsoft.ServiceBus.Configuration.NetTcpRelayBindingCollectionElement`, `netTcpRelayBinding WCF extension`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 759`** (2 nodes): `Microsoft.ServiceBus.Configuration.RelayedOnewayTransportElement`, `onewayRelayTransport WCF extension`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 760`** (2 nodes): `Microsoft.ServiceBus.Configuration.ServiceRegistrySettingsElement`, `serviceRegistrySettings WCF extension`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 761`** (2 nodes): `Microsoft.ServiceBus.Configuration.TcpRelayTransportElement`, `tcpRelayTransport WCF extension`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 762`** (2 nodes): `Microsoft.ServiceBus.Configuration.TransportClientEndpointBehaviorElement`, `transportClientEndpointBehavior WCF extension`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 763`** (2 nodes): `Microsoft.ServiceBus.Configuration.WebHttpRelayBindingCollectionElement`, `webHttpRelayBinding WCF extension`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 764`** (2 nodes): `Microsoft.ServiceBus.Configuration.WS2007HttpRelayBindingCollectionElement`, `ws2007HttpRelayBinding WCF extension`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 765`** (2 nodes): `Microsoft.ServiceBus.Messaging.Configuration.NetMessagingBindingCollectionElement`, `netMessagingBinding WCF extension`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 766`** (2 nodes): `Microsoft.ServiceBus.Messaging.Configuration.NetMessagingTransportExtensionElement`, `netMessagingTransport WCF extension`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 767`** (1 nodes): `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 768`** (1 nodes): `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 769`** (1 nodes): `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 771`** (1 nodes): `ServiceBusExplorer.Controls`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 773`** (1 nodes): `ServiceBusExplorer.Enums`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 774`** (1 nodes): `ServiceBusExplorer.Enums`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 775`** (1 nodes): `ServiceBusExplorer.Enums`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 776`** (1 nodes): `ServiceBusExplorer.Enums`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 777`** (1 nodes): `ServiceBusExplorer.Enums`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 778`** (1 nodes): `ServiceBusExplorer.Enums`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 780`** (1 nodes): `ServiceBusExplorer.Forms`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 781`** (1 nodes): `ServiceBusExplorer`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 782`** (1 nodes): `ServiceBusExplorer.Utilities.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 783`** (1 nodes): `ServiceBusExplorer.Utilities.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 784`** (1 nodes): `ServiceBusExplorer.ServiceBus.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 785`** (1 nodes): `ServiceBusExplorer.Helpers`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 803`** (1 nodes): `Common.csproj`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 804`** (1 nodes): `Common.Pilot.csproj`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 805`** (1 nodes): `EventGridExplorerLibrary.csproj`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 806`** (1 nodes): `EventHubs.csproj`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 807`** (1 nodes): `NotificationHubs.csproj`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 808`** (1 nodes): `NotificationHubs.Pilot.csproj`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 809`** (1 nodes): `Relay.csproj`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 810`** (1 nodes): `ServiceBus.csproj`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 811`** (1 nodes): `ServiceBusExplorer.csproj`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 812`** (1 nodes): `ServiceBusExplorer.Pilot.csproj`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.
- **Thin community `Community 813`** (1 nodes): `Utilities.csproj`
  Too small to be a meaningful cluster - may be noise or needs more connections extracted.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `ServiceBusExplorer.Forms.MainForm` connect `Main Window Commands and Menus` to `Explorer Startup and Resources`, `Message Editing and Submission`, `Namespace Connection Dialog`, `Registration Query Dialog`, `Trackbar Border Styles`, `Queue Message Inspection`, `Session Listener Lifecycle Tests`, `WinForms Dialog Resources`, `Notification Registration Lifetime Editing`, `Build and Release Automation`, `Community 406`, `Checkbox Combo Box`, `Queue Listener Startup and Drain`, `Relay Binding Security`, `Notification Registration Editor`, `Community 497`, `GitHub Release Discovery`, `Entra Tenant Options`, `Property Grid Category Ordering`, `Service Bus Management Mapping`, `Event Hub Load Testing`, `Calendar Grid Columns`, `Explorer Resource Strings`, `Namespace Tree Filtering`, `Subscription Rule Administration`, `Queue Message Filtering`, `Subscription Test Form Layout`, `Search Icons and Logos`, `Notification Registration and Delivery`, `Asynchronous Session Message Handling`, `Community 388`, `Messaging Library Project References`, `Filter Expression Construction`, `Namespace Dashboard Metrics`, `Consumer Group Administration`, `Pilot Editor Concurrency Tests`, `Queue Configuration Editor`, `Control Theme Rendering`, `Property Resource Localization`, `Message Properties and Templates`, `Queue Creation and Updates`, `Namespace Tree Entity Actions`, `Subscription Management Operations`, `Connection Dialog Authentication Tests`, `Community 334`, `Shared Build and Package Settings`, `Scoped Service Bus Clients`, `Topic Test Form Layout`, `Event Hub Management Operations`, `Device Event Payload Formats`, `Hub and Registration Operations`, `Event Grid Tree Navigation`, `Community 460`, `Queue Status Dialog`, `Subscription Rule Editor`, `Messaging Data Plane Compatibility`, `Community 335`, `Producer Cleanup Ordering Tests`, `Subscription Receiver Test Options`, `Event Hub Sender Cleanup`, `Queue Test Message Files`, `Resizable Dropdown Popups`, `Community 540`, `Partition Listener Shutdown`, `Event Hub Inspection Logs`, `Dead Letter Settlement and Recovery`?**
  _High betweenness centrality (0.084) - this node is a cross-community bridge._
- **Why does `ServiceBusExplorer.ServiceBusHelper` connect `Namespace Tree Entity Actions` to `Build and Release Automation`, `Pilot Desktop Build Inputs`, `Subscription Message Grid Actions`, `Queue Test Generator Selection`, `Subscription Receiver Test Options`, `Queue Test Message Files`, `Desktop Connectivity Defaults`, `Trackbar Border Styles`, `Queue Message Inspection`, `Session Listener Lifecycle Tests`, `Event Grid Tree Navigation`, `Community 436`, `Dynamic Property Grid Objects`, `WinForms Control Designer Resources`, `Search Icons and Logos`, `Namespace Connection Dialog`, `Relay Binding Security`, `Animated About Dialog`, `Queue Test Worker Shutdown`, `Notification Registration Editor`, `Community 497`, `GitHub Release Discovery`, `Desktop Message File Model`, `Entra Tenant Options`, `Property Grid Category Ordering`, `Topic Configuration Editor`, `Main Window Entity Views`, `Management Queries and Renames`, `On-Off Device Messages`, `Custom Trackbar Rendering`, `WinForms Dialog Resources`, `Settings Persistence and Defaults`, `Transaction Settlement Progress`, `Subscription Rule Administration`, `Event Hub Load Testing`, `Dual Configuration File Tests`, `Message Properties and Templates`, `Calendar Grid Columns`, `Received Message Metadata Adapter`, `Topic Test Execution`, `Messaging Connection and Management`, `Desktop Application Build Inputs`, `Explorer Resource Strings`, `Namespace Tree Filtering`, `Checkbox Combo Box`, `Queue Filter Expression Builder`, `Service Bus SDK Migration`, `Dark Menu Color Palette`, `Queue and Topic Test Windows`, `Asynchronous Session Message Handling`, `Notification Registration and Delivery`, `Shared Build and Package Settings`, `Notification Hub Management Panel`, `Illustrated Messaging Operations Manual`, `Message Editing and Submission`, `Event Grid Resource Discovery`, `Relay Service Load Testing`, `Namespace and Application Preferences`, `Main Window Commands and Menus`, `Repository and Version Maintenance`, `Partition Listener Monitoring`, `Event Data Envelopes and Sending`, `Queue Configuration Editor`, `Registration View Projection Tests`, `Threshold Brokered Message Generation`, `Message Retrieval Mode Selection`, `Event Grid Topic Clients`, `Windows Phone Notification XML`, `Topic Test Form Layout`, `Regression and Acceptance Scenarios`, `Community 433`, `Subscription Receiver Settlement Options`, `Scheduled Message Cancellation`, `Community 585`, `Subscription Rule Editor`, `Community 540`, `Application Version Display`, `WCF Messaging Binding`, `Central Dependency Compatibility`, `Common Library Build Inputs`?**
  _High betweenness centrality (0.084) - this node is a cross-community bridge._
- **Why does `ServiceBusExplorer.Controls.Grouper` connect `Getting Started and Connection Guides` to `Community 492`, `Queue Test Execution`, `Notification Hub Management Panel`, `Relay Configuration Editor`, `Queue Receiver Settlement Options`, `Namespace Connection Dialog`, `Listener Message Resubmission Tests`, `Community 323`, `Message Editing and Submission`, `Community 351`, `Hub and Registration Operations`, `Received Message Metadata Adapter`, `Property Display Metadata`, `Message Editor Folding Colors`, `Custom Trackbar Rendering`, `Property Grid Category Identifiers`, `Event Data Message Editor`, `Worker Delay Cancellation Tests`, `Main Window Entity Views`, `Transaction Settlement Progress`, `Messaging Connection and Management`, `Dual Configuration File Tests`, `Settings Persistence and Defaults`, `Illustrated Messaging Operations Manual`, `Topic Configuration Editor`, `Namespace Connection Profiles`, `Desktop Connectivity Defaults`, `WinForms Dialog Resources`, `Event Grid Restore Dependencies`, `Desktop Message File Model`, `Container Window Log Commands`, `Event Hub Load Testing`, `Queue Status Dialog`, `Queue Test Form Layout`, `Partition Listener Monitoring`, `Namespace and Application Preferences`, `Namespace Relative Addresses`, `Notification Registration Lifetime Editing`, `Service Bus Management Mapping`, `Windows Header Panel`, `Registration Query Dialog`, `Dead Letter Settlement and Recovery`?**
  _High betweenness centrality (0.038) - this node is a cross-community bridge._
- **What connects `ServiceBusExplorer.Abstractions`, `Azure.ResourceManager.EventHubs`, `EventGridExplorerLibrary.csproj` to the rest of the system?**
  _1535 weakly-connected nodes found - possible documentation gaps or missing edges._
- **Should `Main Window Commands and Menus` be split into smaller, more focused modules?**
  _Cohesion score 0.015567448769866304 - nodes in this community are weakly interconnected._
- **Should `Notification Hub Management Panel` be split into smaller, more focused modules?**
  _Cohesion score 0.01801470588235294 - nodes in this community are weakly interconnected._
- **Should `Namespace Tree Entity Actions` be split into smaller, more focused modules?**
  _Cohesion score 0.021089811734851343 - nodes in this community are weakly interconnected._