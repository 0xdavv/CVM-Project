loadstring "--- Phase 1: Math Calculation ---"
writestring
loadint 2
loadint 3
add
loadint 1
subtract
loadstring "The result of (2 + 3) - 1 is:"
writestring
writestring

loadstring "--- Phase 2: Incr and Decr ---"
writestring
loadint 5
incr
loadstring "5 incremented is:"
writestring
writestring

loadint 5
decr
loadstring "5 decremented is:"
writestring
writestring

loadstring "--- Phase 3: Image Display ---"
writestring
loadimage "C:/Users/adenu/Downloads/test.jpg"
displayimage

loadstring "--- Phase 4: Looping Countdown ---"
writestring
loadint 10
%loopStart% decr
    * %loopStart% decr
gtint 1 loopStart
loadstring "Count ="
writestring
writestring