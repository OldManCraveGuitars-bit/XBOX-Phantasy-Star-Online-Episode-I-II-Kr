# PSO KR data selection. These two callers already have separate branches
# for disc resources and optional update resources. Let the game choose
# its normal disc reader for the exact names in the Korean patch manifest.
.intel_syntax noprefix
.text
.globl _start
_start:
    call 0x29c2a0
    call translated
    jc disc_read
    jmp 0x16de4f
disc_read:
    jmp 0x16df71
.size_probe:
    call 0x29c2a0
    call translated
    jc disc_size
    jmp 0x16e070
disc_size:
    jmp 0x16e150

# EAX points to the game's fully resolved T:\$u\... candidate.
# Keep that path and all registers intact. Carry indicates a match.
translated:
    pushad
    mov ebp, eax
    mov edi, offset groups
group:
    cmp byte ptr [edi], 0
    je miss
    mov esi, ebp
    call prefix
    jc skip_group
    mov ebx, esi
item:
    cmp byte ptr [edi], 0
    je next_group
    mov esi, ebx
    call prefix
    jc item
    cmp byte ptr [esi], 0
    jne item
    popad
    stc
    ret
skip_group:
    cmp byte ptr [edi], 0
    je next_group
    call skip
    jmp skip_group
next_group:
    inc edi
    jmp group
miss:
    popad
    clc
    ret
# Advance past one NUL-terminated pattern. Compare ASCII case-insensitively.
prefix:
    mov dl, byte ptr [edi]
    inc edi
    test dl, dl
    jz equal
    mov al, byte ptr [esi]
    inc esi
    cmp al, 0x2f
    jne letters
    mov al, 0x5c
letters:
    cmp al, 0x41
    jb compare
    cmp al, 0x5a
    ja compare
    add al, 0x20
compare:
    cmp al, dl
    je prefix
skip:
    mov dl, byte ptr [edi]
    inc edi
    test dl, dl
    jnz skip
    stc
    ret
equal:
    clc
    ret
groups:
