#!/bin/sh

cd "$(dirname "$0")" || exit 1

build_dir=../bin/test
dotnet build ../CAB201.csproj -o $build_dir -nologo -v q || exit 1

NC='\033[0m'
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'

total_tests=0
passed_tests=0

run_tests()
{
    if [ ! -d cases/$grade/$color/output ]; then
        mkdir cases/$grade/$color/output
    fi

    # Glob by digit count so tests run in numeric order (0..9, 10..99, 100..999)
    tests_dir="cases/$grade/$color/tests"
    for path in "$tests_dir"/?.txt "$tests_dir"/??.txt "$tests_dir"/???.txt; do
        [ -e "$path" ] || continue
        i=$(basename "$path")
        total_tests=$((total_tests+1))
        test
    done

    echo "${NC}\nPassed $passed_tests/$total_tests tests"
}

test()
{
    # Create or empty the output file so a crash can't leave a stale result behind
    : > "cases/$grade/$color/output/$i"

    echo "${NC}__________________________________________________"
    echo "Testing $grade/$color/$i\n"
    dotnet $build_dir/CAB201.dll $color cases/$grade/$color/tests/$i cases/$grade/$color/output/$i

    if [ ! -s cases/$grade/$color/output/$i ]; then
        echo "${YELLOW}error"
        return
    fi

    diff -b -s cases/$grade/$color/output/$i cases/$grade/$color/answers/$i
    if [ $? -eq 1 ]; then
        echo "${RED}false"
    else
        passed_tests=$((passed_tests+1))
        echo "${GREEN}true"
    fi
}

if [ $# -eq 0 ]; then
    for grade_dir in cases/*/; do
        grade=$(basename "$grade_dir")
        for color_dir in "$grade_dir"*/; do
            color=$(basename "$color_dir")
            run_tests
        done
    done
elif [ $# -eq 1 ]; then
    grade=$1
    for color_dir in "cases/$grade"/*/; do
        color=$(basename "$color_dir")
        run_tests
    done
elif [ $# -eq 2 ]; then
    grade=$1
    color=$2
    run_tests
elif [ $# -eq 3 ]; then
    grade=$1
    color=$2
    i=$3.txt
    test
else
    echo "Usage: ./test.sh [grade] [color] [test]"
fi