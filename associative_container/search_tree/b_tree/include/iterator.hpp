#pragma once
#include "b_tree.hpp"

template<typename tkey, typename tvalue>
class b_tree<tkey, tvalue>::iterator final
{

private:

    std::stack<node *> _path;

public:

    explicit iterator(
        std::stack<node *> const &path):
            _path(path)
    {
        // TODO: ?!
    }

    iterator &operator++()
    {
        // TODO: impl

        return *this;
    }

    iterator operator++(
        int)
    {
        auto this_copy = *this;
        ++*this;
        return this_copy;
    }

    bool operator==(
        iterator const &other) const
    {
        return !(*this != other);
    }

    bool operator!=(
        iterator const &other) const
    {
        return !(*this == other);
    }

    std::tuple<tkey, tvalue &, size_t, size_t> operator*()
    {
        // TODO: unmock
        return std::make_tuple(tkey(), tvalue(), 0, 0);
    }

};