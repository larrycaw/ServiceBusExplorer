# Save a Service Bus message in the .NET 10 Windows pilot

Use **Save** in a queue or subscription Peek viewer or in a message opened from the queue listener.
In the queue listener, right-click a row for **Save Selected Message**. Select several rows and
right-click one of them for **Save Selected Messages**. Right-clicking outside the selection
targets only the clicked delivery. A batch follows the displayed grid order and excludes filtered
rows. If the selection changes during Save As, select the messages again.

Save reads the displayed deliveries locally. It does not peek again, receive, send or settle anything.
The queue listener still completes deliveries during normal processing. Use Peek for non-destructive
inspection. The composer and the separate subscription settlement window have no export command.

| Save As choice | Framework 6.5.0 input | Contents |
| --- | --- | --- |
| JSON template (`.json`) | JSON Template with UTF-8 encoding | One object or an array for multiple messages. The body is always a string, including JSON text. UTF-8 encoding restores the original AMQP Data bytes, including empty bodies, whitespace and any leading BOM. |
| Binary file, body only (`.bin`) | Binary File | One raw AMQP Data body in its original encoding, including non-UTF-8 or arbitrary binary bytes. No properties. |

JSON includes available message and correlation IDs, label, content type, session and partition
keys, addressing, reply fields, TTL and typed application properties. Sequence number and enqueue
time are for inspection only. Framework applies TTL in whole seconds within the signed 32-bit range.
Other finite durations are shown as time spans. No lock, settlement state or scheduling instructions
are recreated. Use the same regional settings when reopening culture-sensitive numbers.

The Framework template supports strings, characters, Boolean and numeric values, GUIDs,
dates and time spans. A key or string that would be trimmed on import, an unsupported property
(such as a URI or byte array), or invalid UTF-8 prevents the entire JSON save. Choose binary for a
single body when appropriate. Neither choice converts AMQP Value or Sequence bodies. XML templates,
legacy object serialization, replay and pilot import are outside this slice.

Use a trusted destination. Exports contain plaintext message data. The default name is generated
without message content. Confirm replacement of an existing file or cancel to keep it. A failed
write leaves the destination untouched. Check the application log for a save error.

## Verification and rollback

The automated tests exercise Save with a substituted file chooser, real listener menu actions,
and the Framework template reader and property conversions. For a manual rollback check, keep
the original files, use disposable copies with the verified Framework 6.5.0 ZIP, and compare
the bytes and typed fields using the input modes above. The Framework queue and topic test tools
can send messages when run. Use an authorized disposable namespace for any live test.

Interactive Windows dialogs, Visual Studio Designer save and reopen, live Azure behavior, and
released-binary rollback require separate checks. The pilot remains opt-in and `net472` remains
the default release.
