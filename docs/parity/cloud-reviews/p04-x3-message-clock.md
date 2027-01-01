# X3 Catfish · Scheduler through the capsule message

The [window pass](p04-x3-dialogue-window-clock.md) originally stopped
on input 1,056 at the first live $60 descriptor. The
[message clock](../../../XSharpShared/Engine/Parity/X3MessageClock.cs)
enters $00:E624 after the player yields. From that installation it
carries the bank $39 reader, wait counter, current batch and scroll.
The private test removes the following descriptors, their stack and
the stored batch, scroll row and visibility fields. The same controller
sample that reached the player controls the message.

## What the task adds

* The first visit takes the fresh dispatch at $813C and appends the
  font request. Subsequent returns take $814B when the wait expires.
  A four-tick character delay leaves three visits that only decrement
  the timer. Holding Start during those visits changes the next batch
  after the return.
* $E921 fetches with an eight-bit index. Crossing a page adds one
  internal cycle. A newline rebases the pointer and clears the index.
  The character, page and delay predicates use the input at their
  individual scheduler visits.
* The ordinary script issues 177 glyph writes and four prompt erasures,
  each two bytes. It scrolls 32 complete rows of 64 bytes and issues
  23 command requests. Its final release at $815A falls on input 1,224.
  The window has already had its turn and starts closing later.

The 166 dispatched visits cost 606,220 intrinsic CPU clocks through
the return to $811B. Each bus step still participates in the live
HDMA scan. No elapsed CPU, transfer or display time is supplied to
this part of the clock.

## The six-clock error

The first timing error after admitting the message was six clocks
early at input 1,059. The old independent CPU cost helper assumed
indexed reads stayed on one page. After the DMA write at $7E:22BC,
TXA resumes and $22C0 executes ADC $05FF,X. Four increments have
already moved X beyond zero. The address crosses into page $06 on
every valid inline record. Charge six clocks after each transfer.
The second activation is 614 CPU clocks after the first.

The [synthetic CPU checks](../../../tools/parity/test_x3_task_resume.py)
now observe the live index before each instruction. The mixed control
with two inline records increases from 11,764 to 11,776 intrinsic
clocks between vector callback and RTI. With eight two-byte records
and only the mandatory OAM DMA it takes 12,438 clocks over the same
interval. One two-byte glyph and one 64-byte row both take 8,140
clocks when measured individually. Their DMA costs differ.

## Continuous checks

| Span | Visits | Discarded posts | Sprite records | Ordinary DMAs | Bytes |
| --- | ---: | ---: | ---: | ---: | ---: |
| Climb | 1,355 | 8 | 9,099 | 4,487 | 1,273,770 |
| Heart Tank | 481 | 0 | 2,298 | 1,359 | 440,224 |
| Neons to Heart Tank | 701 | 0 | 3,922 | 2,365 | 690,912 |

Re-use the same three private camera files and the private dialogue
bus file. The last climb acknowledgement occurs at 5,458,858,412
master clocks. All 307 window displays agree on 68,787 HDMA requests,
2,271,812 stalls in master clocks and 520,844 of those before the
camera. This control still supplies measured actor CPU work and the
scene at the camera boundary. It covers the ordinary capsule script
with paced glyphs and accepted prompts. An unacknowledged prompt,
a deferred page delay or a competing message remains unsupported.
There is no change to gameplay or visual certification.
