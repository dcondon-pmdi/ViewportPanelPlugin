@echo off

set Rhino="C:/Program Files/Rhino 8/System/Rhino.exe"
set script="-RefreshCommand Count=30 _Enter"
set RhinoScript=%Rhino% /nosplash /runscript=%script%

set ok_count=0
set total=20
SETLOCAL ENABLEDELAYEDEXPANSION
for /l %%x in (1, 1, %total%) do (
echo Running iteration %%x
%RhinoScript% || (
echo Failed: 'AccessViolationException' thrown
set /a err_count=err_count+1
)
)

echo Errored %err_count%\%total% times
