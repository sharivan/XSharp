import csv
import json
from pathlib import Path
import tempfile
import unittest

from audit_movie_motion import audit, sha256


class MotionAuditTests(unittest.TestCase):
    def setUp(self):
        self.temp = tempfile.TemporaryDirectory()
        self.addCleanup(self.temp.cleanup)
        self.root = Path(self.temp.name)
        self.source, self.comparison = self.root / "source", self.root / "comparison"
        self.source.mkdir(); self.comparison.mkdir()
        with (self.source / "frames.csv").open("w",newline="") as stream:
            csv.writer(stream).writerows([["frame","x","y","vx","vy"],[0,100,200,0,0],[1,101,202,1,2],[2,102,204,1,2]])
        self.rows = []
        for frame, x, y, vx, vy in [(0,100,200,0,0),(1,101,202,1,2),(2,102,204,1,2)]:
            row = dict(frame=frame)
            for key, value in [("x",x),("y",y),("vx",vx),("vy",vy)]:
                row["original_"+key] = row["xsharp_"+key] = value
                row["d"+key] = row[key+"_residue"] = 0
            self.rows.append(row)
        self.report = dict(referenceSha256=sha256(self.source/"frames.csv"),movieSha256="movie",romSha1="rom",
            firstComparedFrame=0,lastComparedFrame=2,engineBuild="build",timingAssistance=dict(enabled=False),
            firstPositionDifference=None,firstVelocityDifference=None,firstDifference=None,exactFrames=3)
        metadata = dict(trace_sha256=self.report["referenceSha256"],movie_sha256="movie",rom_sha1="rom",
            movie="Synthetic.bk2",input_frames=2,first_captured_frame=0)
        (self.source/"metadata.json").write_text(json.dumps(metadata),encoding="utf-8")
        self.write()

    def write(self):
        with (self.comparison/"comparison.csv").open("w",newline="") as stream:
            writer=csv.DictWriter(stream,fieldnames=self.rows[0].keys());writer.writeheader();writer.writerows(self.rows)
        (self.comparison/"report.json").write_text(json.dumps(self.report),encoding="utf-8")

    def test_excludes_the_aligned_initial_state_from_percentages(self):
        self.rows[1]["x_residue"] = 1
        self.report.update(firstPositionDifference=1,firstDifference=1,exactFrames=2)
        self.write()
        result = audit(self.source,self.comparison)
        self.assertEqual(50,result["metrics"]["position"]["percentage"])
        self.assertEqual(100,result["metrics"]["velocity"]["percentage"])
        self.assertFalse(result["metrics"]["joint"]["every_state_equal"])

    def test_rejects_unquoted_decimal_comma_shifting_camera_and_health(self):
        path = self.comparison / "comparison.csv"
        lines = path.read_text().splitlines()
        lines[0] += ",camera_x,health"
        lines[1] += ",10,16"
        lines[2] += ",10,5,16"
        lines[3] += ",11,16"
        path.write_text("\n".join(lines))
        with self.assertRaisesRegex(ValueError, "column count"):
            audit(self.source, self.comparison)

    def test_rejects_changed_reference_bytes(self):
        with (self.source/"frames.csv").open("a") as stream:stream.write("3,1,1,0,0\n")
        with self.assertRaisesRegex(ValueError,"hash mismatch"):audit(self.source,self.comparison)

    def test_accepts_x1_capture_frame_count_with_verified_consecutive_zero_state(self):
        path=self.source/"metadata.json"
        meta=json.loads(path.read_text())
        meta['frames']=meta.pop('input_frames')
        meta.pop('first_captured_frame')
        path.write_text(json.dumps(meta))
        self.assertEqual(100,audit(self.source,self.comparison)['metrics']['joint']['percentage'])
        self.rows[0]['frame']=1
        self.write()
        with self.assertRaisesRegex(ValueError,'Nonconsecutive'):audit(self.source,self.comparison)

    def test_rejects_a_false_zero_delta(self):
        self.rows[1]["xsharp_x"] += 1
        self.write()
        with self.assertRaisesRegex(ValueError,"difference column"):audit(self.source,self.comparison)

    def test_rejects_missing_input_result_frames(self):
        self.rows.pop();self.write()
        with self.assertRaisesRegex(ValueError,"Missing or extra"):audit(self.source,self.comparison)

    def test_rejects_a_report_that_hides_low_fractional_velocity(self):
        self.rows[1]["vy_residue"] = 1
        self.write()
        with self.assertRaisesRegex(ValueError,"velocity audit"):audit(self.source,self.comparison)

    def test_bounded_suffix_requires_explicit_opt_in_and_preserves_original_frame_numbers(self):
        self.rows = self.rows[1:]
        self.report.update(firstComparedFrame=1,comparedInputFrames=1,exactFrames=2)
        self.write()
        with self.assertRaisesRegex(ValueError,"explicit clip"):
            audit(self.source,self.comparison)
        result = audit(self.source,self.comparison,allow_clip=True)
        self.assertEqual(1,result['first_compared_frame'])
        self.assertEqual(1,result['input_results'])
        self.assertEqual(2,result['original_input_results'])
        self.assertFalse(result['complete_movie'])
        self.report['completeMovie']=True;self.write()
        with self.assertRaisesRegex(ValueError,'cannot claim'):
            audit(self.source,self.comparison,allow_clip=True)
        self.report['completeMovie']=False
        self.rows[1]['x_residue']=1
        self.report.update(firstPositionDifference=2,firstDifference=2,exactFrames=1)
        self.write()
        self.assertEqual(2,audit(self.source,self.comparison,allow_clip=True)['metrics']['joint']['first_difference'])

    def test_clip_cannot_hide_a_missing_source_or_result_frame(self):
        self.rows = self.rows[1:]
        self.report.update(firstComparedFrame=1,comparedInputFrames=1,exactFrames=2)
        self.rows[1]['frame']=3
        self.write()
        with self.assertRaisesRegex(ValueError,'Nonconsecutive'):
            audit(self.source,self.comparison,allow_clip=True)


if __name__ == "__main__":
    unittest.main()
