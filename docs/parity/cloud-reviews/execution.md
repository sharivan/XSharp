# Instruction and conditional branch evidence

The [queue](status.md) and [additional entry probes](follow-ups.md) together ran 567 test methods. Counts below include only instructions actually fetched by those bounded tests on the pinned revisions. A passing test can exercise callees. A hook can supply data or replace a service. The counters describe controlled CPU paths and do not measure console time, gameplay reachability or whole-scene parity.

An instruction counts when its actual bytes, including operand length, match a reviewed instruction at the same file offset. The width column additionally requires M and X to match at least one review of that offset. An opcode with a fixed length can execute under several width combinations. This distinction matters for accumulator and index operations. Relocated code must still match the installed template. The probe records each conditional decision before changing PC, including zero-displacement branches.

| Game | Reviewed starts | Executed | Matching widths | Conditional sites | Visited | Both outcomes | Other starts or lengths |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| X1 | 73,827 | 8,073 | 8,061 | 7,018 | 642 | 480 | 3 |
| X2 | 85,085 | 10,636 | 10,581 | 7,381 | 818 | 556 | 251 |
| X3 | 88,398 | 10,382 | 10,324 | 8,091 | 772 | 548 | 78 |

The [machine-readable record](execution.json) lists partially exercised branches, unmatched instruction runs and all reviews touched. Each run groups adjacent addresses with the same widths, example test and reason. It can include disjoint paths in that test. Use the cited fixture to reproduce it. No unlisted instruction is added to verified byte coverage here. Check the [open transfers](frontier.md) for known predecessors. The next addresses are expressed in the canonical listing’s program bank.

## Reviews assigned to tests

The table includes each review named by the two registers. A review can share code with other pages. Its denominator includes supporting blocks and alternate paths, so these per-page values must not be added together. Width counts here use only the specific page’s decode context.

| Review | Reached / listed | Matching widths | Conditional sites reached / listed | Both outcomes |
| --- | ---: | ---: | ---: | ---: |
| [x1-boot-scheduler](../native-code/x1/x1-boot-scheduler.md) | 102 / 114 | 102 | 5 / 5 | 5 |
| [x1-pool-f6a5-00](../native-code/x1/x1-pool-f6a5-00.md) | 297 / 774 | 290 | 35 / 96 | 11 |
| [x1-service-80b087](../native-code/x1/x1-service-80b087.md) | 286 / 299 | 277 | 15 / 15 | 10 |
| [x1-service-819588](../native-code/x1/x1-service-819588.md) | 68 / 286 | 68 | 2 / 23 | 1 |
| [x1-service-828011](../native-code/x1/x1-service-828011.md) | 83 / 109 | 83 | 4 / 5 | 4 |
| [x1-service-8280b4](../native-code/x1/x1-service-8280b4.md) | 209 / 396 | 209 | 18 / 40 | 16 |
| [x1-shared-808147](../native-code/x1/x1-shared-808147.md) | 53 / 90 | 53 | 2 / 9 | 2 |
| [x1-shared-8088a2](../native-code/x1/x1-shared-8088a2.md) | 116 / 1223 | 116 | 8 / 106 | 4 |
| [x1-shared-80891b](../native-code/x1/x1-shared-80891b.md) | 249 / 669 | 249 | 11 / 34 | 10 |
| [x1-shared-8089e1](../native-code/x1/x1-shared-8089e1.md) | 101 / 101 | 101 | 10 / 10 | 8 |
| [x1-shared-808aea](../native-code/x1/x1-shared-808aea.md) | 128 / 128 | 126 | 8 / 8 | 7 |
| [x1-shared-808be4](../native-code/x1/x1-shared-808be4.md) | 128 / 160 | 128 | 11 / 12 | 9 |
| [x1-shared-80935d](../native-code/x1/x1-shared-80935d.md) | 69 / 80 | 69 | 3 / 3 | 3 |
| [x1-shared-809390](../native-code/x1/x1-shared-809390.md) | 314 / 328 | 314 | 24 / 24 | 20 |
| [x1-shared-809ec3](../native-code/x1/x1-shared-809ec3.md) | 122 / 148 | 122 | 20 / 20 | 18 |
| [x1-shared-809f01](../native-code/x1/x1-shared-809f01.md) | 60 / 67 | 60 | 7 / 7 | 5 |
| [x1-shared-809f0f](../native-code/x1/x1-shared-809f0f.md) | 41 / 47 | 41 | 6 / 6 | 5 |
| [x1-shared-80a1ca](../native-code/x1/x1-shared-80a1ca.md) | 212 / 227 | 212 | 12 / 13 | 11 |
| [x1-shared-80a258](../native-code/x1/x1-shared-80a258.md) | 88 / 88 | 87 | 5 / 5 | 5 |
| [x1-shared-80a2cd](../native-code/x1/x1-shared-80a2cd.md) | 49 / 49 | 49 | 5 / 5 | 5 |
| [x1-shared-80a371](../native-code/x1/x1-shared-80a371.md) | 95 / 103 | 95 | 7 / 8 | 6 |
| [x1-shared-80a441](../native-code/x1/x1-shared-80a441.md) | 57 / 60 | 57 | 5 / 5 | 3 |
| [x1-shared-80a520](../native-code/x1/x1-shared-80a520.md) | 151 / 158 | 151 | 8 / 8 | 7 |
| [x1-shared-80abb0](../native-code/x1/x1-shared-80abb0.md) | 547 / 559 | 546 | 32 / 32 | 30 |
| [x1-shared-80b301](../native-code/x1/x1-shared-80b301.md) | 241 / 460 | 235 | 17 / 32 | 11 |
| [x1-shared-80bad7](../native-code/x1/x1-shared-80bad7.md) | 68 / 86 | 68 | 0 / 1 | 0 |
| [x1-shared-80c262](../native-code/x1/x1-shared-80c262.md) | 116 / 158 | 116 | 10 / 12 | 8 |
| [x1-shared-80c590](../native-code/x1/x1-shared-80c590.md) | 362 / 374 | 362 | 13 / 13 | 13 |
| [x1-shared-80c9ae](../native-code/x1/x1-shared-80c9ae.md) | 98 / 104 | 98 | 0 / 0 | 0 |
| [x1-shared-80cc56](../native-code/x1/x1-shared-80cc56.md) | 185 / 192 | 185 | 16 / 16 | 12 |
| [x1-shared-80d902](../native-code/x1/x1-shared-80d902.md) | 157 / 164 | 157 | 8 / 8 | 8 |
| [x1-shared-80d90b](../native-code/x1/x1-shared-80d90b.md) | 150 / 170 | 150 | 8 / 8 | 8 |
| [x1-shared-80e9d8](../native-code/x1/x1-shared-80e9d8.md) | 98 / 116 | 97 | 10 / 12 | 7 |
| [x1-shared-80ecfb](../native-code/x1/x1-shared-80ecfb.md) | 262 / 278 | 262 | 19 / 19 | 16 |
| [x1-shared-80ee49](../native-code/x1/x1-shared-80ee49.md) | 151 / 159 | 151 | 20 / 20 | 15 |
| [x1-shared-819c85](../native-code/x1/x1-shared-819c85.md) | 84 / 84 | 84 | 9 / 9 | 8 |
| [x1-shared-819e0e](../native-code/x1/x1-shared-819e0e.md) | 120 / 120 | 120 | 7 / 7 | 4 |
| [x1-shared-819fd7](../native-code/x1/x1-shared-819fd7.md) | 76 / 106 | 76 | 19 / 20 | 8 |
| [x1-shared-828538](../native-code/x1/x1-shared-828538.md) | 140 / 183 | 140 | 19 / 25 | 13 |
| [x1-shared-82bca9](../native-code/x1/x1-shared-82bca9.md) | 130 / 138 | 130 | 11 / 14 | 8 |
| [x1-shared-82c4e5](../native-code/x1/x1-shared-82c4e5.md) | 147 / 196 | 147 | 16 / 18 | 5 |
| [x1-shared-82c533](../native-code/x1/x1-shared-82c533.md) | 221 / 226 | 221 | 28 / 28 | 22 |
| [x1-shared-82de86](../native-code/x1/x1-shared-82de86.md) | 194 / 207 | 192 | 19 / 19 | 16 |
| [x1-shared-82dfc0](../native-code/x1/x1-shared-82dfc0.md) | 237 / 246 | 236 | 19 / 20 | 16 |
| [x1-shared-83cbb2](../native-code/x1/x1-shared-83cbb2.md) | 153 / 166 | 153 | 20 / 20 | 6 |
| [x1-shared-83cc52](../native-code/x1/x1-shared-83cc52.md) | 106 / 109 | 106 | 7 / 7 | 4 |
| [x1-shared-83ccbd](../native-code/x1/x1-shared-83ccbd.md) | 85 / 91 | 85 | 5 / 6 | 5 |
| [x1-shared-83cd41](../native-code/x1/x1-shared-83cd41.md) | 120 / 212 | 120 | 14 / 21 | 12 |
| [x1-shared-849156](../native-code/x1/x1-shared-849156.md) | 129 / 195 | 129 | 2 / 5 | 2 |
| [x1-shared-84a041](../native-code/x1/x1-shared-84a041.md) | 124 / 124 | 124 | 11 / 11 | 10 |
| [x1-shared-87a452](../native-code/x1/x1-shared-87a452.md) | 35 / 43 | 35 | 3 / 4 | 3 |
| [x1-shared-87cef3](../native-code/x1/x1-shared-87cef3.md) | 197 / 197 | 196 | 19 / 19 | 18 |
| [x1-stage-variant](../native-code/x1/x1-stage-variant.md) | 194 / 212 | 194 | 15 / 15 | 12 |
| [x1-terrain-slopes](../native-code/x1/x1-terrain-slopes.md) | 114 / 388 | 114 | 2 / 33 | 2 |
| [x2-actor-4c](../native-code/x2/x2-actor-4c.md) | 226 / 853 | 226 | 23 / 53 | 15 |
| [x2-actor-blecker-spotlight](../native-code/x2/x2-actor-blecker-spotlight.md) | 130 / 332 | 129 | 11 / 32 | 5 |
| [x2-actor-disk-boy08](../native-code/x2/x2-actor-disk-boy08.md) | 470 / 1287 | 470 | 45 / 118 | 25 |
| [x2-boot-scheduler](../native-code/x2/x2-boot-scheduler.md) | 208 / 270 | 208 | 16 / 18 | 10 |
| [x2-resource-worker](../native-code/x2/x2-resource-worker.md) | 116 / 124 | 116 | 14 / 14 | 8 |
| [x2-service-00d25a](../native-code/x2/x2-service-00d25a.md) | 264 / 332 | 261 | 18 / 18 | 10 |
| [x2-service-00da22](../native-code/x2/x2-service-00da22.md) | 254 / 391 | 254 | 13 / 16 | 8 |
| [x2-service-018011](../native-code/x2/x2-service-018011.md) | 62 / 257 | 62 | 2 / 18 | 2 |
| [x2-service-07fe93](../native-code/x2/x2-service-07fe93.md) | 133 / 133 | 133 | 8 / 8 | 7 |
| [x2-service-08cb60](../native-code/x2/x2-service-08cb60.md) | 182 / 272 | 182 | 10 / 14 | 8 |
| [x2-service-7e23c0](../native-code/x2/x2-service-7e23c0.md) | 9 / 10 | 9 | 0 / 0 | 0 |
| [x2-service-7e2686](../native-code/x2/x2-service-7e2686.md) | 97 / 103 | 97 | 10 / 10 | 0 |
| [x2-shared-0081bd](../native-code/x2/x2-shared-0081bd.md) | 233 / 487 | 215 | 20 / 33 | 10 |
| [x2-shared-0084e3](../native-code/x2/x2-shared-0084e3.md) | 57 / 57 | 57 | 1 / 1 | 1 |
| [x2-shared-0084f5](../native-code/x2/x2-shared-0084f5.md) | 138 / 138 | 138 | 14 / 14 | 12 |
| [x2-shared-00859d](../native-code/x2/x2-shared-00859d.md) | 158 / 623 | 157 | 1 / 9 | 1 |
| [x2-shared-0087af](../native-code/x2/x2-shared-0087af.md) | 71 / 242 | 71 | 3 / 9 | 3 |
| [x2-shared-00885b](../native-code/x2/x2-shared-00885b.md) | 143 / 143 | 143 | 9 / 9 | 9 |
| [x2-shared-008a5d](../native-code/x2/x2-shared-008a5d.md) | 35 / 35 | 35 | 1 / 1 | 1 |
| [x2-shared-008a8d](../native-code/x2/x2-shared-008a8d.md) | 77 / 77 | 77 | 1 / 1 | 1 |
| [x2-shared-008c80](../native-code/x2/x2-shared-008c80.md) | 277 / 277 | 277 | 14 / 14 | 14 |
| [x2-shared-008df8](../native-code/x2/x2-shared-008df8.md) | 19 / 19 | 19 | 0 / 0 | 0 |
| [x2-shared-008fdb](../native-code/x2/x2-shared-008fdb.md) | 129 / 129 | 129 | 12 / 12 | 12 |
| [x2-shared-00a151](../native-code/x2/x2-shared-00a151.md) | 38 / 38 | 38 | 4 / 4 | 4 |
| [x2-shared-00a6ed](../native-code/x2/x2-shared-00a6ed.md) | 108 / 108 | 108 | 7 / 7 | 5 |
| [x2-shared-00a702](../native-code/x2/x2-shared-00a702.md) | 128 / 128 | 128 | 8 / 8 | 8 |
| [x2-shared-00abcc](../native-code/x2/x2-shared-00abcc.md) | 44 / 44 | 44 | 1 / 1 | 1 |
| [x2-shared-00acff](../native-code/x2/x2-shared-00acff.md) | 215 / 215 | 215 | 13 / 13 | 12 |
| [x2-shared-00b347](../native-code/x2/x2-shared-00b347.md) | 36 / 36 | 36 | 2 / 2 | 1 |
| [x2-shared-00b3a9](../native-code/x2/x2-shared-00b3a9.md) | 98 / 98 | 98 | 6 / 6 | 6 |
| [x2-shared-00b441](../native-code/x2/x2-shared-00b441.md) | 349 / 349 | 349 | 5 / 5 | 5 |
| [x2-shared-00c46e](../native-code/x2/x2-shared-00c46e.md) | 91 / 91 | 91 | 3 / 3 | 3 |
| [x2-shared-00c838](../native-code/x2/x2-shared-00c838.md) | 67 / 67 | 67 | 9 / 9 | 9 |
| [x2-shared-00c8c8](../native-code/x2/x2-shared-00c8c8.md) | 76 / 76 | 76 | 3 / 3 | 3 |
| [x2-shared-00c9c0](../native-code/x2/x2-shared-00c9c0.md) | 32 / 32 | 32 | 0 / 0 | 0 |
| [x2-shared-00cb05](../native-code/x2/x2-shared-00cb05.md) | 55 / 55 | 55 | 0 / 0 | 0 |
| [x2-shared-00d4bb](../native-code/x2/x2-shared-00d4bb.md) | 144 / 144 | 144 | 7 / 7 | 7 |
| [x2-shared-00d5e3](../native-code/x2/x2-shared-00d5e3.md) | 137 / 137 | 137 | 8 / 8 | 8 |
| [x2-shared-00d7e6](../native-code/x2/x2-shared-00d7e6.md) | 147 / 147 | 147 | 8 / 8 | 8 |
| [x2-shared-00e4d5](../native-code/x2/x2-shared-00e4d5.md) | 68 / 68 | 68 | 1 / 1 | 1 |
| [x2-shared-00e56b](../native-code/x2/x2-shared-00e56b.md) | 173 / 173 | 173 | 21 / 21 | 21 |
| [x2-shared-00f013](../native-code/x2/x2-shared-00f013.md) | 240 / 240 | 240 | 30 / 30 | 30 |
| [x2-shared-00f418](../native-code/x2/x2-shared-00f418.md) | 74 / 74 | 74 | 4 / 4 | 4 |
| [x2-shared-00f4a4](../native-code/x2/x2-shared-00f4a4.md) | 71 / 71 | 71 | 5 / 5 | 3 |
| [x2-shared-018115](../native-code/x2/x2-shared-018115.md) | 22 / 22 | 22 | 2 / 2 | 1 |
| [x2-shared-01c2f6](../native-code/x2/x2-shared-01c2f6.md) | 46 / 46 | 46 | 3 / 3 | 2 |
| [x2-shared-01dc7e](../native-code/x2/x2-shared-01dc7e.md) | 51 / 51 | 51 | 3 / 3 | 3 |
| [x2-shared-02a305](../native-code/x2/x2-shared-02a305.md) | 36 / 36 | 36 | 4 / 4 | 4 |
| [x2-shared-02a381](../native-code/x2/x2-shared-02a381.md) | 65 / 72 | 65 | 7 / 7 | 7 |
| [x2-shared-02a4ca](../native-code/x2/x2-shared-02a4ca.md) | 151 / 181 | 151 | 20 / 23 | 16 |
| [x2-shared-02a5e3](../native-code/x2/x2-shared-02a5e3.md) | 88 / 88 | 88 | 9 / 9 | 9 |
| [x2-shared-02a6b2](../native-code/x2/x2-shared-02a6b2.md) | 81 / 106 | 81 | 7 / 11 | 6 |
| [x2-shared-02a82b](../native-code/x2/x2-shared-02a82b.md) | 41 / 65 | 41 | 3 / 5 | 2 |
| [x2-shared-02aa17](../native-code/x2/x2-shared-02aa17.md) | 12 / 12 | 12 | 2 / 2 | 2 |
| [x2-shared-02aa45](../native-code/x2/x2-shared-02aa45.md) | 23 / 23 | 23 | 4 / 4 | 4 |
| [x2-shared-02c11b](../native-code/x2/x2-shared-02c11b.md) | 31 / 31 | 31 | 2 / 2 | 2 |
| [x2-shared-038ab1](../native-code/x2/x2-shared-038ab1.md) | 20 / 20 | 20 | 2 / 2 | 2 |
| [x2-shared-038b11](../native-code/x2/x2-shared-038b11.md) | 61 / 61 | 61 | 4 / 4 | 3 |
| [x2-shared-038b7c](../native-code/x2/x2-shared-038b7c.md) | 40 / 40 | 40 | 2 / 2 | 2 |
| [x2-shared-03963f](../native-code/x2/x2-shared-03963f.md) | 47 / 47 | 47 | 0 / 0 | 0 |
| [x2-shared-039671](../native-code/x2/x2-shared-039671.md) | 174 / 174 | 172 | 7 / 7 | 7 |
| [x2-shared-03b364](../native-code/x2/x2-shared-03b364.md) | 146 / 213 | 146 | 5 / 7 | 5 |
| [x2-shared-03b4ac](../native-code/x2/x2-shared-03b4ac.md) | 89 / 89 | 89 | 6 / 6 | 6 |
| [x2-shared-03b650](../native-code/x2/x2-shared-03b650.md) | 129 / 170 | 129 | 13 / 16 | 10 |
| [x2-shared-04b740](../native-code/x2/x2-shared-04b740.md) | 267 / 267 | 267 | 10 / 10 | 10 |
| [x2-shared-04cb8e](../native-code/x2/x2-shared-04cb8e.md) | 260 / 287 | 260 | 12 / 12 | 12 |
| [x2-shared-07a3c4](../native-code/x2/x2-shared-07a3c4.md) | 70 / 77 | 70 | 6 / 6 | 6 |
| [x2-shared-07fda2](../native-code/x2/x2-shared-07fda2.md) | 277 / 671 | 277 | 18 / 59 | 12 |
| [x2-shared-08c615](../native-code/x2/x2-shared-08c615.md) | 113 / 129 | 113 | 12 / 13 | 9 |
| [x2-shared-08ca5c](../native-code/x2/x2-shared-08ca5c.md) | 83 / 133 | 83 | 3 / 3 | 2 |
| [x2-shared-29c7a7](../native-code/x2/x2-shared-29c7a7.md) | 309 / 560 | 309 | 32 / 52 | 23 |
| [x2-shared-29d2da](../native-code/x2/x2-shared-29d2da.md) | 47 / 47 | 47 | 2 / 2 | 2 |
| [x2-shared-29d2f1](../native-code/x2/x2-shared-29d2f1.md) | 87 / 101 | 87 | 9 / 9 | 8 |
| [x2-shared-2aaf38](../native-code/x2/x2-shared-2aaf38.md) | 304 / 320 | 304 | 20 / 20 | 18 |
| [x2-shared-2add04](../native-code/x2/x2-shared-2add04.md) | 154 / 188 | 154 | 14 / 15 | 13 |
| [x2-shared-2ae6ba](../native-code/x2/x2-shared-2ae6ba.md) | 249 / 283 | 249 | 21 / 24 | 17 |
| [x2-terrain-slopes](../native-code/x2/x2-terrain-slopes.md) | 195 / 535 | 195 | 14 / 56 | 5 |
| [x3-boot-scheduler](../native-code/x3/x3-boot-scheduler.md) | 249 / 281 | 244 | 16 / 18 | 10 |
| [x3-resource-worker](../native-code/x3/x3-resource-worker.md) | 116 / 124 | 116 | 14 / 14 | 8 |
| [x3-service-00b1dc](../native-code/x3/x3-service-00b1dc.md) | 268 / 303 | 268 | 11 / 12 | 7 |
| [x3-service-04c0f7](../native-code/x3/x3-service-04c0f7.md) | 30 / 486 | 30 | 1 / 51 | 0 |
| [x3-service-7e2388](../native-code/x3/x3-service-7e2388.md) | 23 / 23 | 23 | 1 / 1 | 1 |
| [x3-service-7e26a0](../native-code/x3/x3-service-7e26a0.md) | 145 / 150 | 145 | 15 / 15 | 3 |
| [x3-shared-00816e](../native-code/x3/x3-shared-00816e.md) | 150 / 319 | 136 | 19 / 36 | 7 |
| [x3-shared-008555](../native-code/x3/x3-shared-008555.md) | 100 / 100 | 100 | 12 / 12 | 11 |
| [x3-shared-008669](../native-code/x3/x3-shared-008669.md) | 266 / 748 | 252 | 25 / 50 | 12 |
| [x3-shared-0088a2](../native-code/x3/x3-shared-0088a2.md) | 185 / 199 | 185 | 12 / 14 | 9 |
| [x3-shared-008a40](../native-code/x3/x3-shared-008a40.md) | 249 / 249 | 249 | 14 / 14 | 14 |
| [x3-shared-008b7c](../native-code/x3/x3-shared-008b7c.md) | 58 / 93 | 58 | 3 / 4 | 3 |
| [x3-shared-008bb4](../native-code/x3/x3-shared-008bb4.md) | 97 / 105 | 97 | 1 / 2 | 1 |
| [x3-shared-009043](../native-code/x3/x3-shared-009043.md) | 185 / 197 | 185 | 6 / 6 | 4 |
| [x3-shared-009571](../native-code/x3/x3-shared-009571.md) | 112 / 152 | 110 | 3 / 4 | 3 |
| [x3-shared-0095dc](../native-code/x3/x3-shared-0095dc.md) | 249 / 340 | 245 | 15 / 20 | 14 |
| [x3-shared-009619](../native-code/x3/x3-shared-009619.md) | 249 / 268 | 249 | 7 / 8 | 5 |
| [x3-shared-00a370](../native-code/x3/x3-shared-00a370.md) | 113 / 126 | 113 | 11 / 12 | 7 |
| [x3-shared-00a3ae](../native-code/x3/x3-shared-00a3ae.md) | 46 / 46 | 46 | 1 / 1 | 1 |
| [x3-shared-00a3bc](../native-code/x3/x3-shared-00a3bc.md) | 50 / 58 | 50 | 8 / 8 | 6 |
| [x3-shared-00b297](../native-code/x3/x3-shared-00b297.md) | 139 / 141 | 139 | 4 / 4 | 4 |
| [x3-shared-00b67a](../native-code/x3/x3-shared-00b67a.md) | 101 / 122 | 101 | 4 / 9 | 4 |
| [x3-shared-00b819](../native-code/x3/x3-shared-00b819.md) | 220 / 221 | 218 | 5 / 5 | 4 |
| [x3-shared-00b87b](../native-code/x3/x3-shared-00b87b.md) | 206 / 225 | 206 | 15 / 15 | 13 |
| [x3-shared-00ca81](../native-code/x3/x3-shared-00ca81.md) | 119 / 119 | 119 | 8 / 8 | 8 |
| [x3-shared-00cc88](../native-code/x3/x3-shared-00cc88.md) | 145 / 145 | 145 | 11 / 11 | 11 |
| [x3-shared-00d113](../native-code/x3/x3-shared-00d113.md) | 78 / 90 | 78 | 10 / 10 | 10 |
| [x3-shared-00d160](../native-code/x3/x3-shared-00d160.md) | 45 / 48 | 45 | 4 / 4 | 4 |
| [x3-shared-00d1eb](../native-code/x3/x3-shared-00d1eb.md) | 86 / 89 | 86 | 5 / 5 | 5 |
| [x3-shared-00d415](../native-code/x3/x3-shared-00d415.md) | 356 / 709 | 351 | 24 / 63 | 12 |
| [x3-shared-00d451](../native-code/x3/x3-shared-00d451.md) | 37 / 38 | 37 | 1 / 1 | 1 |
| [x3-shared-00d521](../native-code/x3/x3-shared-00d521.md) | 130 / 133 | 130 | 10 / 11 | 6 |
| [x3-shared-00d5b9](../native-code/x3/x3-shared-00d5b9.md) | 35 / 50 | 35 | 0 / 0 | 0 |
| [x3-shared-00d6d6](../native-code/x3/x3-shared-00d6d6.md) | 123 / 128 | 123 | 15 / 15 | 15 |
| [x3-shared-00da7f](../native-code/x3/x3-shared-00da7f.md) | 125 / 125 | 125 | 15 / 15 | 15 |
| [x3-shared-00dd27](../native-code/x3/x3-shared-00dd27.md) | 56 / 58 | 56 | 7 / 7 | 5 |
| [x3-shared-00dd55](../native-code/x3/x3-shared-00dd55.md) | 283 / 317 | 283 | 19 / 19 | 17 |
| [x3-shared-00e66f](../native-code/x3/x3-shared-00e66f.md) | 375 / 375 | 375 | 24 / 24 | 24 |
| [x3-shared-00ea2f](../native-code/x3/x3-shared-00ea2f.md) | 311 / 325 | 311 | 27 / 27 | 25 |
| [x3-shared-00efc9](../native-code/x3/x3-shared-00efc9.md) | 209 / 214 | 209 | 20 / 21 | 20 |
| [x3-shared-00f322](../native-code/x3/x3-shared-00f322.md) | 123 / 128 | 123 | 8 / 8 | 8 |
| [x3-shared-00f3e4](../native-code/x3/x3-shared-00f3e4.md) | 85 / 102 | 85 | 7 / 7 | 6 |
| [x3-shared-01819a](../native-code/x3/x3-shared-01819a.md) | 66 / 206 | 66 | 3 / 13 | 3 |
| [x3-shared-0181d3](../native-code/x3/x3-shared-0181d3.md) | 123 / 132 | 123 | 7 / 7 | 5 |
| [x3-shared-02d5da](../native-code/x3/x3-shared-02d5da.md) | 59 / 141 | 59 | 5 / 12 | 5 |
| [x3-shared-02dff7](../native-code/x3/x3-shared-02dff7.md) | 56 / 88 | 56 | 2 / 6 | 2 |
| [x3-shared-02e572](../native-code/x3/x3-shared-02e572.md) | 122 / 156 | 121 | 6 / 6 | 4 |
| [x3-shared-03822d](../native-code/x3/x3-shared-03822d.md) | 418 / 432 | 418 | 23 / 24 | 15 |
| [x3-shared-039005](../native-code/x3/x3-shared-039005.md) | 350 / 350 | 350 | 19 / 19 | 19 |
| [x3-shared-03a25c](../native-code/x3/x3-shared-03a25c.md) | 68 / 220 | 68 | 17 / 31 | 14 |
| [x3-shared-03afba](../native-code/x3/x3-shared-03afba.md) | 51 / 100 | 51 | 3 / 8 | 3 |
| [x3-shared-03b89f](../native-code/x3/x3-shared-03b89f.md) | 63 / 63 | 63 | 0 / 0 | 0 |
| [x3-shared-03db75](../native-code/x3/x3-shared-03db75.md) | 217 / 217 | 217 | 11 / 11 | 8 |
| [x3-shared-048cd4](../native-code/x3/x3-shared-048cd4.md) | 123 / 154 | 123 | 3 / 4 | 3 |
| [x3-shared-05a216](../native-code/x3/x3-shared-05a216.md) | 135 / 154 | 135 | 9 / 9 | 3 |
| [x3-shared-05b02b](../native-code/x3/x3-shared-05b02b.md) | 69 / 106 | 69 | 4 / 8 | 3 |
| [x3-shared-07caac](../native-code/x3/x3-shared-07caac.md) | 159 / 183 | 147 | 10 / 11 | 6 |
| [x3-shared-07cb3f](../native-code/x3/x3-shared-07cb3f.md) | 152 / 158 | 152 | 7 / 7 | 3 |
| [x3-shared-07de18](../native-code/x3/x3-shared-07de18.md) | 65 / 75 | 65 | 5 / 7 | 4 |
| [x3-shared-07ee2e](../native-code/x3/x3-shared-07ee2e.md) | 144 / 149 | 144 | 8 / 8 | 6 |
| [x3-shared-0884e4](../native-code/x3/x3-shared-0884e4.md) | 110 / 111 | 110 | 6 / 6 | 4 |
| [x3-shared-08d53f](../native-code/x3/x3-shared-08d53f.md) | 203 / 204 | 202 | 13 / 13 | 11 |
| [x3-shared-13c520](../native-code/x3/x3-shared-13c520.md) | 119 / 129 | 119 | 11 / 12 | 9 |
| [x3-shared-3ca805](../native-code/x3/x3-shared-3ca805.md) | 66 / 128 | 66 | 7 / 12 | 5 |
| [x3-shared-3cb069](../native-code/x3/x3-shared-3cb069.md) | 96 / 98 | 96 | 14 / 14 | 8 |
| [x3-shared-3cb082](../native-code/x3/x3-shared-3cb082.md) | 102 / 102 | 102 | 6 / 6 | 5 |
| [x3-shared-3cb0ac](../native-code/x3/x3-shared-3cb0ac.md) | 54 / 57 | 54 | 11 / 11 | 6 |
| [x3-shared-3cb0f6](../native-code/x3/x3-shared-3cb0f6.md) | 216 / 220 | 216 | 25 / 25 | 19 |
| [x3-stage-variant](../native-code/x3/x3-stage-variant.md) | 127 / 214 | 127 | 8 / 14 | 8 |
| [x3-terrain-motion](../native-code/x3/x3-terrain-motion.md) | 28 / 186 | 28 | 1 / 28 | 0 |

Regenerate with `python -B tools/parity/native_review_queue.py --write`.
