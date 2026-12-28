# PSO KR - a disc-only Xbox homebrew launcher for the companion XBE.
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
    mov esi, offset path
    mov ecx, endpath-path
    rep movsb
    push 2
    call dword ptr [__imp__HalReturnToFirmware@4]
failed:
    push 2
    call dword ptr [__imp__HalReturnToFirmware@4]
    ret
path:
    .asciz "\\Device\\CdRom0;pso_kr.xbe"
endpath:
