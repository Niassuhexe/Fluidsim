cmake_minimum_required(VERSION 3.25)

project(Fluidsim LANGUAGES C CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

set(OPENGL_ROOT "C:/OpenGL")

add_executable(Fluidsim
    "Source Files/main.cpp"
    "Source Files/glad.c"
)

target_include_directories(Fluidsim PRIVATE
    "${CMAKE_CURRENT_SOURCE_DIR}/Header Files"
    "${OPENGL_ROOT}/Include"
)

target_link_libraries(Fluidsim PRIVATE
    "${OPENGL_ROOT}/Lib/glfw3.lib"
    opengl32
)