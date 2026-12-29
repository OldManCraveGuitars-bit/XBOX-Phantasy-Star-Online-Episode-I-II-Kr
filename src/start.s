# PSO KR - a disc and HDD Xbox homebrew launcher for the companion XBE.
# Does not mount, write, or remove any files. Launch ABI per nxdk XLaunchXBEEx.
.intel_syntax noprefix
.text
.globl _start
_start:
    cld
    mov ebx, dword ptr [__imp__LaunchDataPage]
    mov esi, [ebx]
    test esi, esi
    jnz have_page
    push 4096
    call dword ptr [__imp__MmAllocateContiguousMemory@4]
    test eax, eax
    jz failed
    mov [ebx], eax
    mov esi, eax
have_page:
    push 1
    push 4096
    push esi
    call dword ptr [__imp__MmPersistContiguousMemory@12]
    mov edi, esi
    xor eax, eax
    mov ecx, 1024
    rep stosd
    mov dword ptr [esi+4], 0x4d53004a
    lea edi, [esi+8]
    # XeImageFileName is a counted ANSI_STRING, not a C string.
    mov eax, dword ptr [__imp__XeImageFileName]
    test eax, eax
    jz disc
    movzx ecx, word ptr [eax]
    cmp ecx, 10
    jb disc
    cmp ecx, 520
    ja disc
    mov esi, [eax+4]
    test esi, esi
    jz disc
    # Require an NT device path. A bare disc name uses the proven DVD path.
    mov eax, [esi]
    or eax, 0x20202000
    cmp eax, 0x7665645c
    jne disc
    mov eax, [esi+4]
    or eax, 0x00202020
    cmp eax, 0x5c656369
    jne disc
    xor edx, edx
    mov ebx, 8
scan:
    mov al, [esi+ebx]
    test al, al
    jz scanned
    cmp al, 0x5c
    je separator
    cmp al, 0x3b
    jne advance
separator:
    mov edx, ebx
advance:
    inc ebx
    cmp ebx, ecx
    jb scan
scanned:
    cmp edx, 8
    jbe disc
    # szLaunchPath is 520 bytes including the semicolon, file name and NUL.
    cmp edx, 520-(endpath-suffix)
    ja disc
    mov ecx, edx
    rep movsb
    mov esi, offset suffix
    mov ecx, endpath-suffix
    jmp copy
disc:
    mov esi, offset path
    mov ecx, endpath-path
copy:
    rep movsb
    push 2
    call dword ptr [__imp__HalReturnToFirmware@4]
failed:
    push 2
    call dword ptr [__imp__HalReturnToFirmware@4]
    ret
path:
    .ascii "\\Device\\CdRom0"
suffix:
    .asciz ";pso_kr.xbe"
endpath:
