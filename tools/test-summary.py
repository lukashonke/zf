#!/usr/bin/env python3
"""Print a compact verdict for a Unity NUnit 3 result XML. Exit 0 only if it parsed and nothing failed."""
import sys
import xml.etree.ElementTree as ET


def main(path):
    try:
        root = ET.parse(path).getroot()
    except (OSError, ET.ParseError) as e:
        print(f"FAIL: cannot read test results {path}: {e}")
        return 1

    cases = root.iter("test-case")
    total = passed = failed = skipped = 0
    failures = []
    for case in cases:
        total += 1
        result = case.get("result")
        if result == "Passed":
            passed += 1
        elif result == "Skipped":
            skipped += 1
        else:
            failed += 1
            message = (case.findtext("failure/message") or case.findtext("reason/message") or "").strip()
            failures.append((case.get("fullname"), result, message))

    duration = float(root.get("duration", 0) or 0)
    print(f"Tests: {total} total, {passed} passed, {failed} failed, {skipped} skipped ({duration:.0f}s)")
    for name, result, message in failures:
        print(f"\n{result.upper()}: {name}")
        lines = message.splitlines()
        # Keep the assertion and the tear-down verdict (game exceptions); drop the long level dump in between.
        shown = lines[:8] + [l for l in lines[8:] if l.startswith("TearDown") or l.startswith("Error in") or "Exception" in l]
        for line in shown[:20]:
            print(f"    {line}")

    if total == 0:
        print("FAIL: no tests ran")
        return 1
    return 1 if failed else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1]))
