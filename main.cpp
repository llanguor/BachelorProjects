#include <iostream>
#include "b_tree.hpp";

int main()
{
    auto tree = new b_tree<std::string, int>(3);
    delete tree;

}

int compare(std::string const & s1, std::string const & s2)
{
    return s1.compare(s2);
}